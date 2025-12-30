using Proxy;

IImage image = new ImageProxy("profile.png");

Console.WriteLine("UI loaded (image not loaded yet)");
Console.WriteLine();

// Image loads only now
image.Display();

Console.WriteLine();

// Image already loaded, reused
image.Display();

Console.ReadLine();