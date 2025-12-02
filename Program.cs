using MailKit.Net.Smtp;
using MimeKit;
using MimeKit.Text;
using MimeKit.Utils;

// mimeKit will be used to build the message. (Mulipurpose internal mail extension)
// mailKit will be used to send the message

var message = new MimeMessage();

var from = new MailboxAddress("Dylan", "dylan@dylanbeattie.net");
message.From.Add(from);// we can have more then one sender according to smtp specification
//But it is never used like that in real life

var to = new MailboxAddress("Nick", "nick@dometrain.com");
message.To.Add(to);

message.Subject = "Let's do a video about email!";

var bb = new BodyBuilder
{
    TextBody = "Hello world in plain Text"
};

var imageEntity = bb.LinkedResources.Add("dog.jpg");// returns instance of mimeEntity
imageEntity.ContentId = MimeUtils.GenerateMessageId();
var htmlBody = $""" 
<p> Hey, look - here's is picutre of my dogs</p>
<img src="cid:{imageEntity.ContentId}" alt="puppy's dogs" />
""";

bb.HtmlBody = htmlBody;
message.Body = bb.ToMessageBody();

using var smtp = new SmtpClient();
await smtp.ConnectAsync("localhost", 1025);
await smtp.SendAsync(message);
await smtp.DisconnectAsync(true); // does clean disconnect. By sending smtp quit command. instead of just closing the connection.
Console.WriteLine("Mail Sent!");