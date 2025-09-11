using System.Data;
namespace Предприятие_Мозайка
{
    public partial class Materials : Form
    {
        private readonly DataBaseContext context;
        private readonly DataBaseContext context1;
        List<Panel> Panels;
        List<Label> Labels;
        List<PictureBox> Images;
        public Materials()
        {
            InitializeComponent();
            context = new DataBaseContext();
            context1 = new DataBaseContext();
            MakeUI();
            MaterialPanel.HorizontalScroll.Enabled = false;
            MaterialPanel.HorizontalScroll.Visible = false;
            MaterialPanel.HorizontalScroll.Maximum = 0;
            MaterialPanel.AutoScroll = true;
        }
        public void MakeUI()
        {
            Panels = new List<Panel>();
            Labels = new List<Label>();
            Images = new List<PictureBox>();

            foreach (var material in context.Material)
            {
                Panels.Add(new Panel());
                Labels.Add(new Label());
                Images.Add(new PictureBox());
                Panels[Panels.Count - 1].Controls.Add(Images[Images.Count - 1]);
                Panels[Panels.Count - 1].Controls.Add(Labels[Labels.Count - 1]);
                Panels[Panels.Count - 1].Location = new Point( 15, (Panels.Count-1) * 120 + 19);
                Panels[Panels.Count - 1].Name = "panel" + Panels.Count;
                Panels[Panels.Count - 1].Size = new Size(700, 100);
                Panels[Panels.Count - 1].TabIndex = 1;
                Panels[Panels.Count - 1].BorderStyle = BorderStyle.FixedSingle;
                Panels[Panels.Count - 1].BackColor = Color.FromArgb(0xAB, 0xCF, 0xCE);
                Labels[Labels.Count - 1].AutoSize = true;
                Labels[Labels.Count - 1].Location = new Point(0, 0);
                Labels[Labels.Count - 1].Name = "label"+ Labels.Count;
                Labels[Labels.Count - 1].Size = new Size(38, 15);
                Labels[Labels.Count - 1].TabIndex = 0;
                decimal OnStorage = context1.MaterialOnStorage.Where(x => x.MaterialID == material.MaterialId).Select(x => x.TotalOnStorage).First();
                var price = PartCost(material, OnStorage).ToString();
                Labels[Labels.Count - 1].Text = material.Type + " | " + material.Name + "\nМинимальное количество на склад    " + material.MinimalAmount + " " +material.UnitOfMeasurement + "\t\t\t   Стоимость партии: " + price + "\n" + "Количество количество на складе    \t" + OnStorage + " " +material.UnitOfMeasurement + "\nЦена: " + material.Price + " р / Единица измерения: " + material.UnitOfMeasurement;
                Images[Images.Count - 1].Location = new Point(570, 0);
                Images[Images.Count - 1].Name = "Image" + Images.Count;
                Images[Images.Count - 1].Size = new Size(100, 100);
                Images[Images.Count - 1].TabIndex = 1;
                Images[Images.Count - 1].TabStop = false;
                Images[Images.Count - 1].SizeMode = PictureBoxSizeMode.Zoom;
                try
                {
                    if (material.Image != null)
                    using (var ms = new MemoryStream(material.Image))
                    {
                        Images[Images.Count - 1].Image = System.Drawing.Image.FromStream(ms);
                    }
                }
                catch { }
                MaterialPanel.Controls.Add(Panels[Panels.Count-1]);
            }
        }
        private decimal PartCost(Material material, decimal OnStorage)
        {
            decimal price;
            if (material.MinimalAmount > OnStorage)
            {
                var NeedMaterial = material.MinimalAmount - OnStorage;
                var NeedPackages = Math.Ceiling(NeedMaterial / material.PackageSize);
                price = NeedPackages * material.Price * material.PackageSize;
            }
            else 
            {
                price = 0.0m;
            }
            return price;
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            context?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
