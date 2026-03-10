using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using DataAccesLayer;

namespace Kvaliteta_zraka_u_RH
{
    public partial class Grafiko1 : Form
    {
        private Favorit postaja1;

        public Grafiko1()
        {
            InitializeComponent();
        }

        public void PostaviOdabranuPostaju(Favorit postaja)
        {
            postaja1 = postaja;
        }

        public void PrijenosPodataka(List<Refresh_Podatci> p1)
        {
            if (p1 == null || p1.Count == 0)
            {
                MessageBox.Show("No data to display.");
                return;
            }

            try
            {  chart1.Series.Clear();
                    chart1.Titles.Clear();

                    List<DateTime> datumi = new List<DateTime>();

                    foreach (var row in p1)
                    {
                        string seriesName = row.oneciscujuca_tvar;

                        if (chart1.Series.IndexOf(seriesName) == -1)
                        {
                            chart1.Series.Add(seriesName);
                            chart1.Series[seriesName].XValueType = ChartValueType.DateTime;
                            chart1.Series[seriesName].ChartType = SeriesChartType.Column;
                            chart1.Legends[0].Font = new Font("Sego UI", 9, FontStyle.Bold);
                            chart1.Series[seriesName].BackSecondaryColor = Color.Transparent;
                        }

                        long rezultat;

                        if (long.TryParse(row.datum_i_vrijeme, out rezultat))
                        {
                            DateTime dt = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(rezultat);
                            double xValue = dt.ToOADate();
                            double yValue = row.vrijednost;

                            chart1.Series[seriesName].Points.AddXY(xValue, yValue);
                            datumi.Add(dt);
                        }
                    }

                    chart1.ChartAreas[0].AxisY.Title = "Mjerna Jedinica";
                    chart1.ChartAreas[0].AxisY.LineColor = Color.AliceBlue;
                    chart1.ChartAreas[0].AxisY.LabelStyle.Font = new Font("Sego UI", 9, FontStyle.Bold);
                    chart1.ChartAreas[0].AxisY.LabelStyle.ForeColor = Color.AliceBlue;
                    chart1.ChartAreas[0].AxisY.TitleFont = new Font("Sego UI", 11, FontStyle.Bold);
                    chart1.ChartAreas[0].AxisY.TitleForeColor = Color.AliceBlue;
                    chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.AliceBlue;
                    chart1.ChartAreas[0].AxisY.MajorTickMark.LineColor = Color.AliceBlue;
                    chart1.ChartAreas[0].AxisY.MajorGrid.Interval = 2;

                    chart1.ChartAreas[0].AxisX.Title = "Vrijeme i Datum";
                    chart1.ChartAreas[0].AxisX.LabelStyle.Format = "HH:mm:ss\n dd.MM.yyyy";
                    chart1.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    chart1.ChartAreas[0].AxisX.LabelStyle.ForeColor = Color.AliceBlue;
                    chart1.ChartAreas[0].AxisX.TitleFont = new Font("Sego UI", 11, FontStyle.Bold);
                    chart1.ChartAreas[0].AxisX.TitleForeColor = Color.AliceBlue;
                    chart1.ChartAreas[0].AxisX.LineColor = Color.AliceBlue;
                    chart1.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.AliceBlue;
                    chart1.ChartAreas[0].AxisX.MajorTickMark.LineColor = Color.AliceBlue;
                    chart1.ChartAreas[0].AxisX.IntervalType = DateTimeIntervalType.Hours;
                    chart1.ChartAreas[0].AxisX.Interval = 2;
                    chart1.ChartAreas[0].AxisX.LabelStyle.Angle = -70;

                    chart1.Titles.Add($"Podatci za postaju {postaja1.naziv}");
                    chart1.Titles[0].Alignment = ContentAlignment.TopCenter;
                    chart1.Titles[0].Font = new Font("Segoe UI", 16, FontStyle.Bold);
                    chart1.Titles[0].ForeColor = Color.AliceBlue;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }
    }
}



