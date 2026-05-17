using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace HR1
{
    public partial class FormReports : Form
    {
        private DatabaseHelper db = new DatabaseHelper();

        private Chart chartStatus = new Chart();
        private Chart chartSource = new Chart();
        private Chart chartVacancy = new Chart();
        private Chart chartExperience = new Chart();

        public FormReports()
        {
            InitializeComponent();
            LoadReports();
        }

        private void InitializeComponent()
        {
            this.Text = "Отчёты";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.WhiteSmoke;

            var scrollPanel = new FlowLayoutPanel()
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(20)
            };
            this.Controls.Add(scrollPanel);

            InitChart(chartStatus);
            InitChart(chartSource);
            InitChart(chartVacancy);
            InitChart(chartExperience);

            scrollPanel.Controls.Add(CreateChartPanel("Воронка найма по статусам", chartStatus, "StatusChart"));
            scrollPanel.Controls.Add(CreateChartPanel("Кандидаты по источникам", chartSource, "SourceChart"));
            scrollPanel.Controls.Add(CreateChartPanel("Топ вакансий по кандидатам", chartVacancy, "VacancyChart"));
            scrollPanel.Controls.Add(CreateChartPanel("Распределение кандидатов по опыту", chartExperience, "ExperienceChart"));
        }

        private void InitChart(Chart chart)
        {
            chart.BackColor = Color.White;
            chart.ChartAreas.Add(new ChartArea() { BackColor = Color.White });
            chart.Legends.Add(new Legend() { BackColor = Color.White });
        }

        private Panel CreateChartPanel(string title, Chart chart, string filePrefix)
        {
            var panel = new Panel()
            {
                Width = this.ClientSize.Width - 40,
                Height = 500,
                Margin = new Padding(0, 0, 0, 15),
                BackColor = Color.White
            };

            var lbl = new Label()
            {
                Text = title,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleLeft
            };

            chart.Dock = DockStyle.Fill;

            var btnPdf = new Button()
            {
                Text = "📄 Сохранить как PDF",
                Dock = DockStyle.Bottom,
                Height = 35,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(63, 81, 181),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            Chart localChart = chart;
            string prefix = filePrefix;
            btnPdf.Click += (sender, e) => SaveChartAsPdf(localChart, prefix);

            panel.Controls.Add(chart);
            panel.Controls.Add(btnPdf);
            panel.Controls.Add(lbl);
            return panel;
        }

        private void SaveChartAsPdf(Chart chart, string defaultName)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.FileName = defaultName + ".pdf";
                sfd.Filter = "PDF документ|*.pdf";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    int oldWidth = chart.Width;
                    int oldHeight = chart.Height;
                    chart.Width = 1600;
                    chart.Height = 900;

                    using (var ms = new MemoryStream())
                    {
                        chart.SaveImage(ms, ChartImageFormat.Png);
                        ms.Position = 0;

                        PdfDocument document = new PdfDocument();
                        document.Info.Title = defaultName;
                        PdfPage page = document.AddPage();

                        double dpi = 96;
                        page.Width = XUnit.FromPoint(chart.Width * 72 / dpi);
                        page.Height = XUnit.FromPoint(chart.Height * 72 / dpi);

                        using (XGraphics gfx = XGraphics.FromPdfPage(page))
                        {
                            XImage image = XImage.FromStream(ms);
                            gfx.DrawImage(image, 0, 0, page.Width, page.Height);
                        }
                        document.Save(sfd.FileName);
                    }

                    chart.Width = oldWidth;
                    chart.Height = oldHeight;
                    MessageBox.Show("Диаграмма сохранена в PDF!", "Готово",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void LoadReports()
        {
            LoadStatusChart();
            LoadSourceChart();
            LoadVacancyChart();
            LoadExperienceChart();
        }

        private void LoadStatusChart()
        {
            DataTable dt = db.GetDataTable(@"
        SELECT s.id, s.name, COUNT(cv.id) AS cnt
        FROM statuses s
        LEFT JOIN candidate_vacancy cv ON s.id = cv.status_id
        GROUP BY s.id, s.name
        ORDER BY s.id");
            chartStatus.Series.Clear();

            var series = new Series("Воронка найма")
            {
                ChartType = SeriesChartType.Bar,
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 9),
                // Раскраска столбцов вручную
                Color = Color.SteelBlue
            };

            // Добавим точки вручную, чтобы задать цвета
            foreach (DataRow row in dt.Rows)
            {
                string statusName = row["name"].ToString();
                int count = Convert.ToInt32(row["cnt"]);
                int idx = series.Points.AddXY(statusName, count);
                // Цвет в зависимости от статуса (холодный -> тёплый)
                switch (statusName)
                {
                    case "Новый": series.Points[idx].Color = Color.LightBlue; break;
                    case "На рассмотрении": series.Points[idx].Color = Color.SkyBlue; break;
                    case "Тестовое задание": series.Points[idx].Color = Color.Orange; break;
                    case "Интервью с HR": series.Points[idx].Color = Color.Gold; break;
                    case "Техническое интервью": series.Points[idx].Color = Color.DarkOrange; break;
                    case "Оффер": series.Points[idx].Color = Color.Green; break;
                    case "Отказ кандидата": series.Points[idx].Color = Color.Red; break;
                    case "Отказ компании": series.Points[idx].Color = Color.DarkRed; break;
                    case "Резерв": series.Points[idx].Color = Color.Gray; break;
                    default: series.Points[idx].Color = Color.SteelBlue; break;
                }
            }

            chartStatus.Series.Add(series);
            chartStatus.ChartAreas[0].AxisX.Interval = 1;
            chartStatus.ChartAreas[0].AxisY.Title = "Количество кандидатов";
            chartStatus.ChartAreas[0].AxisX.Title = "Статус";
            chartStatus.Titles.Clear();
            chartStatus.Titles.Add(new Title("Воронка найма", Docking.Top,
                new Font("Segoe UI", 10, FontStyle.Bold), Color.Black));
        }

        private void LoadSourceChart()
        {
            DataTable dt = db.GetDataTable(@"
                SELECT s.name, COUNT(c.id) AS cnt
                FROM candidates c
                LEFT JOIN sources s ON c.source_id = s.id
                WHERE s.name IS NOT NULL
                GROUP BY s.name
                ORDER BY cnt DESC");
            chartSource.Series.Clear();
            var series = new Series("Источники")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 8)
            };
            foreach (DataRow row in dt.Rows)
            {
                series.Points.AddXY(row["name"].ToString(), Convert.ToInt32(row["cnt"]));
            }
            chartSource.Series.Add(series);
            chartSource.ChartAreas[0].AxisX.Interval = 1;
            chartSource.Titles.Clear();
            chartSource.Titles.Add(new Title("Кандидаты по источникам", Docking.Top,
                new Font("Segoe UI", 9, FontStyle.Bold), Color.Black));
        }

        private void LoadVacancyChart()
        {
            DataTable dt = db.GetDataTable(@"
                SELECT v.title, COUNT(cv.id) AS cnt
                FROM vacancies v
                LEFT JOIN candidate_vacancy cv ON v.id = cv.vacancy_id
                WHERE v.is_active = true
                GROUP BY v.id, v.title
                ORDER BY cnt DESC
                LIMIT 5");
            chartVacancy.Series.Clear();
            var series = new Series("Вакансии")
            {
                ChartType = SeriesChartType.Bar,
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 8)
            };
            foreach (DataRow row in dt.Rows)
            {
                series.Points.AddXY(row["title"].ToString(), Convert.ToInt32(row["cnt"]));
            }
            chartVacancy.Series.Add(series);
            chartVacancy.ChartAreas[0].AxisX.Interval = 1;
            chartVacancy.Titles.Clear();
            chartVacancy.Titles.Add(new Title("Топ вакансий по кандидатам", Docking.Top,
                new Font("Segoe UI", 9, FontStyle.Bold), Color.Black));
        }

        private void LoadExperienceChart()
        {
            DataTable dt = db.GetDataTable(@"
                SELECT experience, COUNT(id) AS cnt
                FROM candidates
                WHERE experience IS NOT NULL AND experience != ''
                GROUP BY experience
                ORDER BY CASE experience
                    WHEN 'Без опыта' THEN 1
                    WHEN 'От 1 до 3 лет' THEN 2
                    WHEN 'От 3 до 6 лет' THEN 3
                    WHEN 'Более 6 лет' THEN 4
                    ELSE 5
                END");
            chartExperience.Series.Clear();
            var series = new Series("Опыт")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 8)
            };
            foreach (DataRow row in dt.Rows)
            {
                series.Points.AddXY(row["experience"].ToString(), Convert.ToInt32(row["cnt"]));
            }
            chartExperience.Series.Add(series);
            chartExperience.Titles.Clear();
            chartExperience.Titles.Add(new Title("Распределение по опыту", Docking.Top,
                new Font("Segoe UI", 9, FontStyle.Bold), Color.Black));
        }
    }
}