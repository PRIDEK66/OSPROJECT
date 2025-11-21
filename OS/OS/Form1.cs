using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // -----------------------------------------------------
            // CPU Setup
            // -----------------------------------------------------
            dgvCPU.Visible = false;
            dgvCPU.Columns.Clear();
            dgvCPU.ColumnCount = 4;

            dgvCPU.Columns[0].Name = "PID";
            dgvCPU.Columns[0].HeaderText = "Process ID";

            dgvCPU.Columns[1].Name = "Arrival";
            dgvCPU.Columns[1].HeaderText = "Arrival Time";

            dgvCPU.Columns[2].Name = "Burst";
            dgvCPU.Columns[2].HeaderText = "Burst Time";

            dgvCPU.Columns[3].Name = "Priority";
            dgvCPU.Columns[3].HeaderText = "Priority";
            dgvCPU.Columns[3].Visible = false;

            cmbCPUScheduling.Items.AddRange(new string[] {
                "First-Come, First-Served (FCFS)",
                "Shortest Job First (Non-preemptive)",
                "Shortest Job First (Preemptive - SRTF)",
                "Priority Scheduling (Non-preemptive)",
                "Priority Scheduling (Preemptive)",
                "Round Robin"
            });
            cmbCPUScheduling.SelectedIndex = 0;

            nudNumProcesses.Value = 4;
            nudQuantum.Value = 2;
            lblQuantum.Visible = false;
            nudQuantum.Visible = false;

            dgvCPUResults.ColumnCount = 8;
            dgvCPUResults.Columns[0].Name = "PID";
            dgvCPUResults.Columns[1].Name = "Arrival";
            dgvCPUResults.Columns[2].Name = "Burst";
            dgvCPUResults.Columns[3].Name = "Start";
            dgvCPUResults.Columns[4].Name = "Completion";
            dgvCPUResults.Columns[5].Name = "Turnaround";
            dgvCPUResults.Columns[6].Name = "Waiting";
            dgvCPUResults.Columns[7].Name = "Response";
            dgvCPUResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // -----------------------------------------------------
            // Disk Setup
            // -----------------------------------------------------
            dgvDisk.Visible = true;
            dgvDisk.Columns.Clear();
            dgvDisk.ColumnCount = 1;
            dgvDisk.Columns[0].Name = "Track";
            dgvDisk.Columns[0].HeaderText = "Track Number";
            dgvDisk.Columns[0].Width = 150;
            dgvDisk.AllowUserToAddRows = true;

            cmbDiskAlgo.Items.AddRange(new string[] {
                "First-Come, First-Served (FCFS)",
                "SCAN",
                "C-SCAN",
                "LOOK",
                "C-LOOK"
            });
            cmbDiskAlgo.SelectedIndex = 0;
        }

        #region CPU Scheduling

        private void btnCreateProcesses_Click(object sender, EventArgs e)
        {
            dgvCPU.Visible = true;
            int n = (int)nudNumProcesses.Value;
            dgvCPU.Rows.Clear();
            dgvCPU.AllowUserToAddRows = false;

            for (int i = 1; i <= n; i++)
            {
                dgvCPU.Rows.Add("P" + i, 0, 1, 0);
            }

            MessageBox.Show("Please fill in the process details. Use only numbers for Arrival Time, Burst Time, and Priority.",
                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cmbCPUScheduling_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selected = cmbCPUScheduling.SelectedItem?.ToString() ?? "";

            lblQuantum.Visible = false;
            nudQuantum.Visible = false;

            if (dgvCPU.Columns.Count >= 4)
            {
                dgvCPU.Columns["Priority"].Visible = false;
            }

            if (selected.Contains("Round Robin"))
            {
                lblQuantum.Visible = true;
                nudQuantum.Visible = true;
            }
            else if (selected.Contains("Priority"))
            {
                if (dgvCPU.Columns.Count >= 4)
                    dgvCPU.Columns["Priority"].Visible = true;
            }
        }

        private void btnRunCPU_Click(object sender, EventArgs e)
        {
            try
            {
                var algorithm = cmbCPUScheduling.SelectedItem?.ToString() ?? "";
                var processes = ReadCPUProcesses();

                if (processes.Count == 0)
                {
                    MessageBox.Show("Please create and fill the process table first.");
                    return;
                }

                List<GanttEntry> gantt = null;

                if (algorithm.Contains("FCFS"))
                {
                    gantt = RunFCFS(processes);
                }
                else if (algorithm.Contains("Shortest Job") && algorithm.Contains("Non-preemptive"))
                {
                    gantt = RunSJFNonPreemptive(processes);
                }
                else if (algorithm.Contains("SRTF") || (algorithm.Contains("Shortest Job") && algorithm.Contains("Preemptive")))
                {
                    gantt = RunSJFPreemptive(processes);
                }
                else if (algorithm.Contains("Priority") && algorithm.Contains("Non-preemptive"))
                {
                    gantt = RunPriorityNonPreemptive(processes);
                }
                else if (algorithm.Contains("Priority") && algorithm.Contains("Preemptive"))
                {
                    gantt = RunPriorityPreemptive(processes);
                }
                else if (algorithm.Contains("Round Robin"))
                {
                    int quantum = (int)nudQuantum.Value;

                    if (quantum <= 0)
                    {
                        MessageBox.Show("Time quantum must be greater than 0.");
                        return;
                    }

                    gantt = RunRoundRobin(processes, quantum);
                }
                else
                {
                    MessageBox.Show("Please select an algorithm.");
                    return;
                }

                ComputeAndDisplayCPUResults(processes, gantt);
                pnlGantt.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private List<CPUProcess> ReadCPUProcesses()
        {
            var list = new List<CPUProcess>();

            foreach (DataGridViewRow row in dgvCPU.Rows)
            {
                if (row.IsNewRow) continue;

                string pid = Convert.ToString(row.Cells[0].Value) ?? "";

                if (!ValidateNumericCell(row.Cells[1].Value, "Arrival Time", row.Index + 1))
                    return new List<CPUProcess>();

                if (!ValidateNumericCell(row.Cells[2].Value, "Burst Time", row.Index + 1))
                    return new List<CPUProcess>();

                if (dgvCPU.Columns["Priority"].Visible &&
                    !ValidateNumericCell(row.Cells[3].Value, "Priority", row.Index + 1))
                    return new List<CPUProcess>();

                int arrival = ToInt(row.Cells[1].Value);
                int burst = ToInt(row.Cells[2].Value);
                int priority = ToInt(row.Cells[3].Value);

                if (burst <= 0)
                {
                    MessageBox.Show($"Row {row.Index + 1}: Burst Time must be greater than 0.",
                        "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return new List<CPUProcess>();
                }

                list.Add(new CPUProcess
                {
                    PID = string.IsNullOrWhiteSpace(pid) ? "P" + (list.Count + 1) : pid,
                    Arrival = Math.Max(0, arrival),
                    Burst = Math.Max(0, burst),
                    Priority = priority,
                    Remaining = Math.Max(0, burst)
                });
            }

            return list.OrderBy(p => p.Arrival).ThenBy(p => p.PID).ToList();
        }

        private bool ValidateNumericCell(object value, string fieldName, int rowNum)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                MessageBox.Show($"Row {rowNum}: {fieldName} cannot be empty.",
                    "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int result;
            if (!int.TryParse(value.ToString(), out result))
            {
                MessageBox.Show($"Row {rowNum}: {fieldName} must be a valid number. No letters or symbols allowed.",
                    "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (result < 0)
            {
                MessageBox.Show($"Row {rowNum}: {fieldName} cannot be negative.",
                    "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private int ToInt(object o)
        {
            if (o == null) return 0;
            int v;
            int.TryParse(o.ToString(), out v);
            return v;
        }

        private List<GanttEntry> RunFCFS(List<CPUProcess> procs)
        {
            int time = 0;
            var gantt = new List<GanttEntry>();
            var copy = procs.Select(p => p.Clone()).OrderBy(p => p.Arrival).ThenBy(p => p.PID).ToList();

            foreach (var p in copy)
            {
                if (time < p.Arrival)
                    time = p.Arrival;

                p.Start = time;
                p.Completion = time + p.Burst;
                gantt.Add(new GanttEntry { PID = p.PID, Start = time, End = time + p.Burst });
                time += p.Burst;
            }

            return gantt;
        }

        private List<GanttEntry> RunSJFNonPreemptive(List<CPUProcess> procs)
        {
            int time = 0;
            var gantt = new List<GanttEntry>();
            var remain = procs.Select(p => p.Clone()).ToList();
            int completed = 0;
            int n = remain.Count;

            while (completed < n)
            {
                var available = remain.Where(p => p.Arrival <= time && p.Completion == 0)
                                      .OrderBy(p => p.Burst)
                                      .ThenBy(p => p.Arrival)
                                      .ThenBy(p => p.PID)
                                      .ToList();

                if (available.Count == 0)
                {
                    time++;
                    continue;
                }

                var p = available.First();
                p.Start = time;
                p.Completion = time + p.Burst;
                gantt.Add(new GanttEntry { PID = p.PID, Start = p.Start, End = p.Completion });
                time = p.Completion;
                completed++;
            }

            return gantt;
        }

        private List<GanttEntry> RunSJFPreemptive(List<CPUProcess> procs)
        {
            var list = procs.Select(p => p.Clone()).OrderBy(p => p.Arrival).ToList();
            var segments = new List<GanttEntry>();
            int time = 0;
            int finished = 0;
            int n = list.Count;

            while (finished < n)
            {
                var available = list.Where(p => p.Arrival <= time && p.Remaining > 0)
                                    .OrderBy(p => p.Remaining)
                                    .ThenBy(p => p.Arrival)
                                    .ThenBy(p => p.PID)
                                    .ToList();

                if (available.Count == 0)
                {
                    time++;
                    continue;
                }

                var cur = available.First();
                int start = time;
                cur.Remaining -= 1;
                time++;
                int end = time;

                segments.Add(new GanttEntry { PID = cur.PID, Start = start, End = end });

                if (cur.Remaining == 0)
                {
                    cur.Completion = time;
                    finished++;
                }
            }

            return MergeGanttSegments(segments);
        }

        private List<GanttEntry> RunPriorityNonPreemptive(List<CPUProcess> procs)
        {
            int time = 0;
            var gantt = new List<GanttEntry>();
            var remain = procs.Select(p => p.Clone()).ToList();
            int completed = 0;
            int n = remain.Count;

            while (completed < n)
            {
                var available = remain.Where(p => p.Arrival <= time && p.Completion == 0)
                                      .OrderBy(p => p.Priority)
                                      .ThenBy(p => p.Arrival)
                                      .ThenBy(p => p.PID)
                                      .ToList();

                if (available.Count == 0)
                {
                    time++;
                    continue;
                }

                var p = available.First();
                p.Start = time;
                p.Completion = time + p.Burst;
                gantt.Add(new GanttEntry { PID = p.PID, Start = p.Start, End = p.Completion });
                time = p.Completion;
                completed++;
            }

            return gantt;
        }

        private List<GanttEntry> RunPriorityPreemptive(List<CPUProcess> procs)
        {
            var list = procs.Select(p => p.Clone()).OrderBy(p => p.Arrival).ToList();
            var segments = new List<GanttEntry>();
            int time = 0;
            int finished = 0;
            int n = list.Count;

            while (finished < n)
            {
                var available = list.Where(p => p.Arrival <= time && p.Remaining > 0)
                                    .OrderBy(p => p.Priority)
                                    .ThenBy(p => p.Arrival)
                                    .ThenBy(p => p.PID)
                                    .ToList();

                if (available.Count == 0)
                {
                    time++;
                    continue;
                }

                var cur = available.First();
                int start = time;
                cur.Remaining -= 1;
                time++;
                int end = time;

                segments.Add(new GanttEntry { PID = cur.PID, Start = start, End = end });

                if (cur.Remaining == 0)
                {
                    cur.Completion = time;
                    finished++;
                }
            }

            return MergeGanttSegments(segments);
        }

        private List<GanttEntry> RunRoundRobin(List<CPUProcess> procs, int quantum)
        {
            var list = procs.Select(p => p.Clone()).OrderBy(p => p.Arrival).ToList();
            var segments = new List<GanttEntry>();
            var q = new Queue<CPUProcess>();
            int idx = 0;
            int time = 0;
            var added = new HashSet<string>();

            while (idx < list.Count || q.Count > 0)
            {
                while (idx < list.Count && list[idx].Arrival <= time)
                {
                    if (!added.Contains(list[idx].PID))
                    {
                        q.Enqueue(list[idx]);
                        added.Add(list[idx].PID);
                        idx++;
                    }
                }

                if (q.Count == 0)
                {
                    if (idx < list.Count)
                    {
                        time = list[idx].Arrival;
                        continue;
                    }
                    break;
                }

                var cur = q.Dequeue();

                if (cur.Start == -1)
                    cur.Start = time;

                int run = Math.Min(quantum, cur.Remaining);
                segments.Add(new GanttEntry { PID = cur.PID, Start = time, End = time + run });
                time += run;
                cur.Remaining -= run;

                while (idx < list.Count && list[idx].Arrival <= time)
                {
                    if (!added.Contains(list[idx].PID))
                    {
                        q.Enqueue(list[idx]);
                        added.Add(list[idx].PID);
                        idx++;
                    }
                }

                if (cur.Remaining > 0)
                    q.Enqueue(cur);
                else
                    cur.Completion = time;
            }

            return MergeGanttSegments(segments);
        }

        private List<GanttEntry> MergeGanttSegments(List<GanttEntry> segments)
        {
            if (segments == null || segments.Count == 0) return new List<GanttEntry>();

            var ordered = segments.OrderBy(s => s.Start).ToList();
            var merged = new List<GanttEntry>();
            var cur = ordered[0];

            for (int i = 1; i < ordered.Count; i++)
            {
                var s = ordered[i];

                if (s.PID == cur.PID && s.Start <= cur.End)
                {
                    cur.End = Math.Max(cur.End, s.End);
                }
                else
                {
                    merged.Add(cur);
                    cur = s;
                }
            }

            merged.Add(cur);
            return merged;
        }

        private void ComputeAndDisplayCPUResults(List<CPUProcess> procs, List<GanttEntry> gantt)
        {
            var pidStart = new Dictionary<string, int>();
            var pidCompletion = new Dictionary<string, int>();

            if (gantt != null)
            {
                foreach (var seg in gantt)
                {
                    if (!pidStart.ContainsKey(seg.PID))
                        pidStart[seg.PID] = seg.Start;

                    if (!pidCompletion.ContainsKey(seg.PID) || seg.End > pidCompletion[seg.PID])
                        pidCompletion[seg.PID] = seg.End;
                }
            }

            foreach (var p in procs)
            {
                p.Start = pidStart.ContainsKey(p.PID) ? pidStart[p.PID] : -1;
                p.Completion = pidCompletion.ContainsKey(p.PID) ? pidCompletion[p.PID] : 0;
                p.Turnaround = p.Completion > 0 ? p.Completion - p.Arrival : 0;
                p.Waiting = p.Turnaround - p.Burst;

                if (p.Completion > 0 && p.Start >= 0)
                    p.Response = p.Start - p.Arrival;
                else
                    p.Response = 0;
            }

            txtATAT.Text = procs.Count > 0 ? procs.Average(x => x.Turnaround).ToString("F2") : "0";
            txtAWT.Text = procs.Count > 0 ? procs.Average(x => x.Waiting).ToString("F2") : "0";
            txtART.Text = procs.Count > 0 ? procs.Average(x => x.Response).ToString("F2") : "0";

            dgvCPUResults.Rows.Clear();
            foreach (var p in procs)
            {
                dgvCPUResults.Rows.Add(p.PID, p.Arrival, p.Burst, p.Start, p.Completion, p.Turnaround, p.Waiting, p.Response);
            }

            lastGantt = gantt ?? new List<GanttEntry>();
        }

        private List<GanttEntry> lastGantt = new List<GanttEntry>();

        private void pnlGantt_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.White);

            if (lastGantt == null || lastGantt.Count == 0) return;

            int min = lastGantt.Min(x => x.Start);
            int max = lastGantt.Max(x => x.End);
            int total = Math.Max(1, max - min);

            int width = pnlGantt.Width - 40;
            int height = pnlGantt.Height - 40;
            int y = 10;
            var font = new Font("Arial", 9);

            g.DrawLine(Pens.Black, 20, y + height / 2, 20 + width, y + height / 2);

            var pidBrush = new Dictionary<string, Brush>();
            foreach (var seg in lastGantt)
            {
                if (!pidBrush.ContainsKey(seg.PID))
                {
                    int h = Math.Abs(seg.PID.GetHashCode()) % 360;
                    Color c = HsvToColor(h, 0.5f, 0.95f);
                    pidBrush[seg.PID] = new SolidBrush(c);
                }
            }

            foreach (var seg in lastGantt)
            {
                float x1 = 20 + (seg.Start - min) * (float)width / total;
                float x2 = 20 + (seg.End - min) * (float)width / total;
                float w = Math.Max(4, x2 - x1);

                var brush = pidBrush[seg.PID];

                g.FillRectangle(brush, x1, y, w, height / 2);
                g.DrawRectangle(Pens.Black, x1, y, w, height / 2);
                g.DrawString(seg.PID, font, Brushes.Black, x1 + 3, y + 3);
                g.DrawString(seg.Start.ToString(), font, Brushes.Black, x1 - 3, y + height / 2 + 2);
                g.DrawString(seg.End.ToString(), font, Brushes.Black, x2 - 3, y + height / 2 + 2);
            }

            foreach (var b in pidBrush.Values) (b as IDisposable)?.Dispose();
        }

        private Color HsvToColor(int h, float s, float v)
        {
            float hf = h / 60f;
            int i = (int)Math.Floor(hf) % 6;
            float f = hf - (float)Math.Floor(hf);

            float p = v * (1 - s);
            float q = v * (1 - f * s);
            float t = v * (1 - (1 - f) * s);

            float r = 0, gg = 0, b = 0;
            switch (i)
            {
                case 0: r = v; gg = t; b = p; break;
                case 1: r = q; gg = v; b = p; break;
                case 2: r = p; gg = v; b = t; break;
                case 3: r = p; gg = q; b = v; break;
                case 4: r = t; gg = p; b = v; break;
                case 5: r = v; gg = p; b = q; break;
            }

            return Color.FromArgb(200, (int)(r * 255), (int)(gg * 255), (int)(b * 255));
        }

        #endregion

        #region Disk Scheduling

        private void btnCreateDisk_Click(object sender, EventArgs e)
        {
            dgvDisk.Rows.Clear();
        }

        private void btnRunDisk_Click(object sender, EventArgs e)
        {
            try
            {
                var algo = cmbDiskAlgo.SelectedItem?.ToString() ?? "";
                var reqs = ReadDiskRequests();
                int head = (int)nudInitialHead.Value;

                if (reqs.Count == 0)
                {
                    MessageBox.Show("Please enter disk track requests in the table.");
                    return;
                }

                List<int> order = null;

                if (algo.Contains("FCFS"))
                {
                    order = RunDiskFCFS(reqs);
                }
                else if (algo == "SCAN")
                {
                    // SCAN typically hits the end (DiskSize-1) before reversing
                    order = RunSCAN(reqs, head, (int)nudDiskSize.Value);
                }
                else if (algo == "C-SCAN")
                {
                    // C-SCAN: Head -> End -> 0 -> Remaining
                    order = RunCSCAN(reqs, head, (int)nudDiskSize.Value);
                }
                else if (algo == "LOOK")
                {
                    order = RunLOOK(reqs, head);
                }
                else if (algo == "C-LOOK")
                {
                    order = RunCLOOK(reqs, head);
                }
                else
                {
                    MessageBox.Show("Please select a disk scheduling algorithm.");
                    return;
                }

                lstDiskOrder.Items.Clear();
                lstDiskOrder.Items.Add("Starting Position: " + head);
                lstDiskOrder.Items.Add("-------------------");

                int prevPos = head;
                int totalMovement = 0;
                int stepNum = 1;

                foreach (var r in order)
                {
                    int movement = Math.Abs(r - prevPos);
                    totalMovement += movement;
                    lstDiskOrder.Items.Add($"Step {stepNum}: {prevPos} Å® {r} = |{r} - {prevPos}| = {movement}");
                    prevPos = r;
                    stepNum++;
                }

                lstDiskOrder.Items.Add("-------------------");
                lstDiskOrder.Items.Add($"Total: {totalMovement}");

                txtTotalHead.Text = totalMovement.ToString();
                lastDiskOrder = order;
                lastDiskHead = head;
                pnlDisk.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private List<int> ReadDiskRequests()
        {
            var list = new List<int>();
            int rowIndex = 1;

            foreach (DataGridViewRow row in dgvDisk.Rows)
            {
                if (row.IsNewRow) continue;

                var val = row.Cells[0].Value;

                if (val == null || string.IsNullOrWhiteSpace(val.ToString()))
                {
                    continue;
                }

                int trackNum;
                if (!int.TryParse(val.ToString(), out trackNum))
                {
                    MessageBox.Show($"Row {rowIndex}: Track Number must be a valid number. No letters or symbols allowed.",
                        "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return new List<int>();
                }

                if (trackNum < 0)
                {
                    MessageBox.Show($"Row {rowIndex}: Track Number cannot be negative.",
                        "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return new List<int>();
                }

                int diskSize = (int)nudDiskSize.Value;
                if (trackNum > diskSize)
                {
                    MessageBox.Show($"Row {rowIndex}: Track Number ({trackNum}) cannot exceed Disk Size ({diskSize}).",
                        "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return new List<int>();
                }

                list.Add(trackNum);
                rowIndex++;
            }

            return list;
        }

        private List<int> RunDiskFCFS(List<int> requests)
        {
            return new List<int>(requests);
        }

        private List<int> RunSCAN(List<int> requests, int head, int diskSize)
        {
            var order = new List<int>();
            var left = requests.Where(r => r < head).OrderByDescending(r => r).ToList();
            var right = requests.Where(r => r >= head).OrderBy(r => r).ToList();

            // Standard SCAN goes to the end before reversing (e.g. towards high end)
            order.AddRange(right);

            // If not already at the end, hit the boundary
            if (order.Count > 0 && order.Last() != diskSize - 1)
            {
                order.Add(diskSize - 1);
            }
            else if (order.Count == 0)
            {
                // If no right requests, still might need to hit wall if moving right is default
                order.Add(diskSize - 1);
            }

            order.AddRange(left);

            return order;
        }

        // UPDATED C-SCAN LOGIC
        private List<int> RunCSCAN(List<int> requests, int head, int diskSize)
        {
            var order = new List<int>();
            var left = requests.Where(r => r < head).OrderBy(r => r).ToList();
            var right = requests.Where(r => r >= head).OrderBy(r => r).ToList();

            // 1. Head -> Max (Right side)
            order.AddRange(right);

            // Hit Max Boundary if not already there
            if (order.Count == 0 || order.Last() != diskSize - 1)
            {
                order.Add(diskSize - 1);
            }

            // 2. Jump to 0
            order.Add(0);

            // 3. 0 -> Remaining (Left side)
            order.AddRange(left);

            return order;
        }

        private List<int> RunLOOK(List<int> requests, int head)
        {
            var order = new List<int>();
            var left = requests.Where(r => r < head).OrderByDescending(r => r).ToList();
            var right = requests.Where(r => r >= head).OrderBy(r => r).ToList();

            order.AddRange(right);
            order.AddRange(left);

            return order;
        }

        private List<int> RunCLOOK(List<int> requests, int head)
        {
            var order = new List<int>();
            var left = requests.Where(r => r < head).OrderBy(r => r).ToList();
            var right = requests.Where(r => r >= head).OrderBy(r => r).ToList();

            order.AddRange(right);
            order.AddRange(left);

            return order;
        }

        private int ComputeTotalMovement(List<int> order, int head)
        {
            int total = 0;
            int cur = head;

            foreach (var r in order)
            {
                total += Math.Abs(cur - r);
                cur = r;
            }

            return total;
        }

        private List<int> lastDiskOrder = new List<int>();
        private int lastDiskHead = 0;

        // UPDATED PAINT: GRAPH FROM 0 TO DISKSIZE-1
        private void pnlDisk_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.White);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if (lastDiskOrder == null || lastDiskOrder.Count == 0) return;

            int head = lastDiskHead;

            var allPositions = new List<int> { head };
            allPositions.AddRange(lastDiskOrder);

            // --- FIXED RANGE: 0 to DiskSize - 1 ---
            int minTrack = 0;
            int maxTrack = (int)nudDiskSize.Value - 1;
            int trackRange = maxTrack - minTrack;
            if (trackRange == 0) trackRange = 100; // prevent divide by zero

            int totalSteps = allPositions.Count;

            // Layout
            int marginLeft = 60;
            int marginRight = 40;
            int marginTop = 40;
            int marginBottom = 40;

            int graphWidth = pnlDisk.Width - marginLeft - marginRight;
            int graphHeight = pnlDisk.Height - marginTop - marginBottom;

            var font = new Font("Arial", 9);
            var boldFont = new Font("Arial", 10, FontStyle.Bold);

            // Mapping Functions
            Func<int, float> mapX = (trackVal) =>
            {
                // Ensure value is clamped to range to prevent drawing off screen if input error
                int safeVal = Math.Max(minTrack, Math.Min(trackVal, maxTrack));
                float pct = (float)(safeVal - minTrack) / trackRange;
                return marginLeft + (pct * graphWidth);
            };

            Func<int, float> mapY = (stepIndex) =>
            {
                float pct = (float)stepIndex / (Math.Max(1, totalSteps - 1));
                return marginTop + (pct * graphHeight);
            };

            // --- GRID & AXES ---
            using (Pen gridPen = new Pen(Color.LightGray, 1))
            {
                gridPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
                int gridCount = 10;
                for (int i = 0; i <= gridCount; i++)
                {
                    int val = minTrack + (trackRange * i / gridCount);
                    float x = mapX(val);
                    g.DrawLine(gridPen, x, marginTop, x, marginTop + graphHeight);

                    string label = val.ToString();
                    float txtW = g.MeasureString(label, font).Width;
                    g.DrawString(label, font, Brushes.Gray, x - txtW / 2, marginTop - 20);
                }
            }

            using (Pen axisPen = new Pen(Color.Black, 2))
            {
                g.DrawLine(axisPen, marginLeft, marginTop, marginLeft + graphWidth, marginTop);
                g.DrawLine(axisPen, marginLeft, marginTop, marginLeft, marginTop + graphHeight);
            }

            g.DrawString("Track Number (0 -> Max)", boldFont, Brushes.Black, marginLeft + graphWidth / 2 - 60, 5);
            g.DrawString("Time", boldFont, Brushes.Black, 5, marginTop + graphHeight / 2);

            // --- DRAW PATH ---
            using (Pen linePen = new Pen(Color.Blue, 2))
            {
                for (int i = 0; i < totalSteps - 1; i++)
                {
                    float x1 = mapX(allPositions[i]);
                    float y1 = mapY(i);
                    float x2 = mapX(allPositions[i + 1]);
                    float y2 = mapY(i + 1);

                    g.DrawLine(linePen, x1, y1, x2, y2);
                    g.FillEllipse(Brushes.Red, x1 - 4, y1 - 4, 8, 8);

                    if (i > 0)
                        g.DrawString($"{i}", font, Brushes.DarkRed, x1 + 8, y1 - 5);
                }

                // Last Point
                float lastX = mapX(allPositions[totalSteps - 1]);
                float lastY = mapY(totalSteps - 1);
                g.FillEllipse(Brushes.Red, lastX - 4, lastY - 4, 8, 8);
                g.DrawString("End", font, Brushes.DarkRed, lastX + 8, lastY - 5);
            }

            // Start Point
            float startX = mapX(head);
            float startY = mapY(0);
            g.FillEllipse(Brushes.Green, startX - 6, startY - 6, 12, 12);
            g.DrawString("Start", boldFont, Brushes.DarkGreen, startX + 10, startY - 5);

            font.Dispose();
            boldFont.Dispose();
        }

        #endregion
    }

    #region Helper Classes

    public class CPUProcess
    {
        public string PID { get; set; } = "";
        public int Arrival { get; set; } = 0;
        public int Burst { get; set; } = 0;
        public int Priority { get; set; } = 0;
        public int Remaining { get; set; } = 0;
        public int Start { get; set; } = -1;
        public int Completion { get; set; } = 0;
        public int Turnaround { get; set; } = 0;
        public int Waiting { get; set; } = 0;
        public int Response { get; set; } = 0;

        public CPUProcess Clone()
        {
            return new CPUProcess
            {
                PID = this.PID,
                Arrival = this.Arrival,
                Burst = this.Burst,
                Priority = this.Priority,
                Remaining = this.Remaining,
                Start = -1,
                Completion = 0
            };
        }
    }

    public class GanttEntry
    {
        public string PID { get; set; }
        public int Start { get; set; }
        public int End { get; set; }
    }

    #endregion
}