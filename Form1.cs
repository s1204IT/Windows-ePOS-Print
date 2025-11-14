using System.Net.Http.Headers;
using System.Xml.Linq;

namespace ePOS_Print
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private XNamespace epos = "http://www.epson-pos.com/schemas/2011/03/epos-print";

        private async void send_Click(object sender, EventArgs e)
        {
            if (ipAddr.Text == "")
            {
                MessageBox.Show("IPアドレスを入力してください", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (devId.Text == "")
            {
                MessageBox.Show("デバイスIDを入力してください", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (xml.Text == "")
            {
                MessageBox.Show("XMLを入力してください", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // URL of ePOS-Print supported TM printer
            string address = "http://" + ipAddr.Text + "/cgi-bin/epos/service.cgi?devid=" + devId.Text + "&timeout=10000";

            // Create print document (String)
            string req = @"
                <s:Envelope xmlns:s='http://schemas.xmlsoap.org/soap/envelope/'>
                    <s:Body>" +
                        xml.Text +
                        @"</s:Body>
                </s:Envelope>
            ";
            HttpContent content = new StringContent(req);

            // Send print document
            Application.UseWaitCursor = true;
            HttpClient client = new HttpClient();
            content.Headers.ContentType = MediaTypeHeaderValue.Parse("text/xml; charset=utf-8");
            content.Headers.Add("SOAPAction", "\"\"");
            try
            {
                HttpResponseMessage msg = await client.PostAsync(address, content);

                // Receive response document
                XElement res = XElement.Parse(await msg.Content.ReadAsStringAsync());

                // Parse response document
                var c = from el in res.Descendants(epos + "response") select el.Attribute("success");
                MessageBox.Show(c.First().Value, "実行結果", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"エラーが発生しました。\r\n詳細: {ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Application.UseWaitCursor = false;
            }
        }
    }
}
