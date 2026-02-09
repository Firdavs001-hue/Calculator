namespace Project;
using System;
using System.Drawing;
using System.Windows.Forms;

public static class ButtonFactory
{
    public static Button CreateButton(
        string text,
        int x,
        int y,
        EventHandler handler)
    {
        Button btn = new Button();
        btn.Text = text;
        btn.Size = new Size(60,50);
        btn.Location = new Point(x,y);
        btn.Font = new Font("Arial", 12, FontStyle.Bold);

        if("C±%/*-+".Contains(text))
            btn.BackColor = Color.Orange;
        else if (text == "=")
            btn.BackColor = Color.DarkOrange;
        else
            btn.BackColor = Color.LightGray;
        
        btn.Click += handler;

        return btn;

    }
}
