using OtoServisSatis.Entities;
using System.Net;
using System.Net.Mail;

namespace OtoServisSatis.WebUI.Utils
{
    public class MailHelper
    {
        public static async Task SendMailAsync(Musteri musteri)
        {
            SmtpClient smtpClient = new SmtpClient("mail.siteadresi.com",587);
            smtpClient.Credentials = new NetworkCredential("emailKullanıcıad", "emailşifre");
            smtpClient.EnableSsl = false;
            MailMessage message = new MailMessage();
            message.From = new MailAddress("info@siteadi.com");
            message.To.Add("info@siteadi.com");
            message.To.Add("bilgi@siteadi.com");
            message.Subject = "Siteden Mesaj Geldi";
            message.Body = $"Mail Bilgileri <hr/> Ad Soyad:{musteri.Adi} {musteri.Soyadi}<hr/>  İlgilendiği Arac Id: {musteri.AracId} <hr/> Email: {musteri .Email} <hr/>{musteri .Telefon } <hr/> {musteri .Notlar }  ";
            message.IsBodyHtml = true;
            await smtpClient.SendMailAsync(message);
            smtpClient.Dispose();
        }
    }
}

