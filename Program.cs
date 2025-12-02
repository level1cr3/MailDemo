using MailKit.Net.Smtp;
using MimeKit;
using MimeKit.Text;

// mimeKit will be used to build the message. (Mulipurpose internal mail extension)
// mailKit will be used to send the message

var message = new MimeMessage();

var from = new MailboxAddress("Dylan", "dylan@dylanbeattie.net");
message.From.Add(from);// we can have more then one sender according to smtp specification
//But it is never used like that in real life

var to = new MailboxAddress("Nick", "nick@dometrain.com");
message.To.Add(to);

message.Subject = "Let's do a video about email!";
message.Body = new TextPart(TextFormat.Html)
{
    Text = """
    Hey Nick,

    Let's do a video about how to get started sending email with C# and .NET.
    I think that would be awesome - What do you say ?

    - Dylan
    """
}; // we are using raw string litteral here (introduced in C# 11 in 2022). We can create multi-line string and since closing tag is indented C# complier will
   // strip the leading white space from each line.


using var smtp = new SmtpClient();
await smtp.ConnectAsync("localhost", 1025);
await smtp.SendAsync(message);
await smtp.DisconnectAsync(true); // does clean disconnect. By sending smtp quit command. instead of just closing the connection.
Console.WriteLine("Mail Sent!");