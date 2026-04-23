namespace BarcodeGeneratorApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            BarcodePdfGenerator generator = new BarcodePdfGenerator();
            string filePath = @"D:\Barcodes\Barcodes.pdf";

            generator.GenerateBarcodesPdf(filePath);
        }
    }
}
