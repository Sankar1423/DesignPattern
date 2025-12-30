//In UI systems, controls and platforms change independently. Bridge separates UI controls from rendering
//logic using composition, avoiding class explosion and improving flexibility.

using Bridge;

IRenderer windows = new WindowsRenderer();
IRenderer linux = new LinuxRenderer();

UIControl button = new Button(windows);
button.Draw();

UIControl textBox = new TextBox(linux);
textBox.Draw();

Console.ReadLine();
