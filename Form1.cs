using System;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;
namespace Email
{
    public partial class Form1 : Form
    {
        private string selectFilePath = " ";
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn tệp đính kèm";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectFilePath = ofd.FileName;
                    lblAttachment.Text = selectFilePath;
                }
            }
        }
        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                btnSend.Enabled = false;
                btnSend.Text = "Đang gửi...";
                // Khoi tao noi dung thu ho tro tieng viet
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(txtFrom.Text.Trim());
                mail.To.Add(txtTo.Text.Trim());

                mail.Subject = txtSubject.Text;
                mail.SubjectEncoding = Encoding.UTF8; // Đảm bảo tiêu đề tiếng việt

                mail.Body = txtBody.Text;
                mail.BodyEncoding = Encoding.UTF8;
                mail.IsBodyHtml = false;
                // Dinh kem tep neu nguoi dung chon
                if (!string.IsNullOrEmpty(selectFilePath))
                {
                    Attachment attachment = new Attachment(selectFilePath);
                    mail.Attachments.Add(attachment);
                }
                // Cau hinh ket noi toi SMTP Server cua Gmail ( Cong 587)
                SmtpClient smtp = new SmtpClient("smtp" + ".gmail.com", 587);
                smtp.EnableSsl = true;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(txtFrom.Text.Trim(), txtPassword.Text.Trim());
                // Thuc hien gui thu
                smtp.Send(mail);
                MessageBox.Show("Gửi email thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi email" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
                btnSend.Text = "Gửi email";
            }
        }
    }
}
