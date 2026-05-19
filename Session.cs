namespace LibTrack
{
    public static class Session
    {
        public static int    UserId   { get; set; }
        public static string UserName { get; set; }
        public static string Role     { get; set; }
        public static string Course   { get; set; }

        public static void Clear()
        {
            UserId   = 0;
            UserName = string.Empty;
            Role     = string.Empty;
            Course   = string.Empty;
        }
    }
}
