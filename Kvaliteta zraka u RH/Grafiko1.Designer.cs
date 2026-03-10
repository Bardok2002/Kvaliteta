
namespace Kvaliteta_zraka_u_RH
{
    partial class Grafiko1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // chart1
            // 
            this.chart1.BackColor = System.Drawing.Color.Teal;
            this.chart1.BackImage = "C:\\Users\\user\\Desktop\\Kvaliteta zraka u Republici Hrvatskoj 4\\Kvaliteta zraka u R" +
    "epublici Hrvatskoj\\Dizajn bez naslova (18).png";
            this.chart1.BackImageWrapMode = System.Windows.Forms.DataVisualization.Charting.ChartImageWrapMode.Scaled;
            this.chart1.BackSecondaryColor = System.Drawing.Color.Black;
            this.chart1.BorderlineColor = System.Drawing.Color.Black;
            this.chart1.BorderSkin.BackColor = System.Drawing.Color.Transparent;
            this.chart1.BorderSkin.BackImageWrapMode = System.Windows.Forms.DataVisualization.Charting.ChartImageWrapMode.Unscaled;
            this.chart1.BorderSkin.BackSecondaryColor = System.Drawing.Color.White;
            chartArea1.BackColor = System.Drawing.Color.Transparent;
            chartArea1.BackImageTransparentColor = System.Drawing.Color.Teal;
            chartArea1.BackSecondaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            chartArea1.Name = "ChartArea1";
            chartArea1.ShadowColor = System.Drawing.Color.Teal;
            this.chart1.ChartAreas.Add(chartArea1);
            this.chart1.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.BackColor = System.Drawing.Color.Transparent;
            legend1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            legend1.ForeColor = System.Drawing.Color.AliceBlue;
            legend1.HeaderSeparatorColor = System.Drawing.Color.AliceBlue;
            legend1.IsTextAutoFit = false;
            legend1.ItemColumnSeparatorColor = System.Drawing.Color.AliceBlue;
            legend1.Name = "Legend1";
            legend1.TitleBackColor = System.Drawing.Color.AliceBlue;
            legend1.TitleFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            legend1.TitleForeColor = System.Drawing.Color.AliceBlue;
            legend1.TitleSeparatorColor = System.Drawing.Color.AliceBlue;
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(0, 0);
            this.chart1.Margin = new System.Windows.Forms.Padding(2);
            this.chart1.Name = "chart1";
            this.chart1.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
            this.chart1.PaletteCustomColors = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(43)))), ((int)(((byte)(43))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(100)))), ((int)(((byte)(100))))),
        System.Drawing.Color.DarkCyan,
        System.Drawing.Color.SeaGreen,
        System.Drawing.Color.MediumSeaGreen,
        System.Drawing.Color.MediumAquamarine,
        System.Drawing.Color.Turquoise,
        System.Drawing.Color.LightSeaGreen,
        System.Drawing.Color.MediumTurquoise,
        System.Drawing.Color.DarkSlateGray,
        System.Drawing.Color.PaleTurquoise,
        System.Drawing.Color.CadetBlue,
        System.Drawing.Color.DarkTurquoise,
        System.Drawing.Color.LightBlue,
        System.Drawing.Color.PowderBlue,
        System.Drawing.Color.DeepSkyBlue,
        System.Drawing.Color.SkyBlue,
        System.Drawing.Color.LightSkyBlue,
        System.Drawing.Color.SteelBlue,
        System.Drawing.Color.DodgerBlue,
        System.Drawing.Color.SlateGray,
        System.Drawing.Color.LightSlateGray,
        System.Drawing.Color.LightSteelBlue,
        System.Drawing.Color.CornflowerBlue,
        System.Drawing.Color.RoyalBlue,
        System.Drawing.Color.MidnightBlue,
        System.Drawing.Color.Navy,
        System.Drawing.Color.DarkBlue,
        System.Drawing.Color.MediumBlue,
        System.Drawing.Color.Blue,
        System.Drawing.Color.OliveDrab,
        System.Drawing.Color.YellowGreen,
        System.Drawing.Color.DarkOliveGreen,
        System.Drawing.Color.ForestGreen,
        System.Drawing.Color.LimeGreen};
            this.chart1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            series1.ChartArea = "ChartArea1";
            series1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            series1.LabelForeColor = System.Drawing.Color.AliceBlue;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(600, 366);
            this.chart1.TabIndex = 1;
            this.chart1.Text = "chart1";
            // 
            // Grafiko1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.chart1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Grafiko1";
            this.Text = "Grafiko1";
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}