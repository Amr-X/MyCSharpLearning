using System.Net;
using System.Text;

var listener = new HttpListener();
listener.Prefixes.Add("http://localhost:8080/");
listener.Start();

// We will come to this and deal with servers before ASP.Net
while (true)
{
    var context = listener.GetContext();
    var response = context.Response;

    string message = "Hello World"; // Just to understand why we need threads
    // This "Hello World" is like nothing to do
    // What if for example we need to call some API or Database or Get a big file or video We will be waiting doing nothing
    // Our main thread will be blocked until we get what we want, This is fine for one request, But if we 100 request 99 requests will be waiting for the I/O operation for our first request
    byte[] buffer = Encoding.UTF8.GetBytes(message);

    response.ContentLength64 = buffer.Length;
    response.OutputStream.Write(buffer, 0, buffer.Length);
    response.Close();
}
