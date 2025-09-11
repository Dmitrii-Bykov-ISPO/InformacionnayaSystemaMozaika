namespace Предприятие_Мозайка
{
    public partial class MaterialsChoose : Form
    {
        private Employee user;
        public MaterialsChoose(Employee user)
        {
            this.user = user;
            InitializeComponent();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            var materialForm = new DataViewForm("Material", user);
            materialForm.Show();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var materialForm = new Materials();
            materialForm.Show();
        }
    }
}
