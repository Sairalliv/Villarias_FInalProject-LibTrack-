using System.Drawing;

namespace LibTrack
{
    public static class AppColors
    {
        public static readonly Color DarkMaroon     = Color.FromArgb(107,  0,   0);  
        public static readonly Color Gold      = Color.FromArgb(201, 162,  39);  
        public static readonly Color LightGold    = Color.FromArgb(245, 230, 180);  
        public static readonly Color PageBg       = Color.FromArgb(250, 247, 242); 
        public static readonly Color White        = Color.White;
        public static readonly Color Border       = Color.FromArgb(224, 210, 185); 
        public static readonly Color DarkText     = Color.FromArgb(34,   34,  34);
        public static readonly Color GrayText     = Color.FromArgb(120, 120, 120);
        public static readonly Color Available    = Color.FromArgb(39,  174,  96);
        public static readonly Color Borrowed     = Color.FromArgb(192,  57,  43);
        public static readonly Color Overdue      = Color.FromArgb(230, 126,  34);
        public static readonly Color SidebarHover = Color.FromArgb(74,    0,   0);  
    }

    public static class AppFonts
    {
        public static readonly Font Title   = new Font("Segoe UI", 18f, FontStyle.Bold);
        public static readonly Font Heading = new Font("Segoe UI", 13f, FontStyle.Bold);
        public static readonly Font SubHead = new Font("Segoe UI", 10f, FontStyle.Bold);
        public static readonly Font Body    = new Font("Segoe UI", 10f, FontStyle.Regular);
        public static readonly Font Small   = new Font("Segoe UI", 8.5f, FontStyle.Regular);
        public static readonly Font NavBtn  = new Font("Segoe UI", 10f, FontStyle.Regular);
        public static readonly Font Badge   = new Font("Segoe UI", 8f, FontStyle.Bold);
    }
}
