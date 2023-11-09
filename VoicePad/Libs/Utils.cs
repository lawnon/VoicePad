namespace VoicePad.Libs;

public static class Utils
{
    private static char[] delimeters = { '\r', '\n', ':', '.', ';', ',' };
    private static bool prvTextIsCmd = false;

    public const String txt = "txt";

    #region Commands
    private class Commands
    {
        public const String Bullet = "Bullet";
    }
    #endregion

    public static String GetTitel(String text, String type)
    {
        int initialIndex = 0;
        int lastIndex = 63;

        String tmptext = text.Substring(initialIndex, Math.Min(text.Length, lastIndex));
        if (tmptext.Substring(initialIndex, 1) == System.Environment.NewLine)
        {
            tmptext = tmptext.Remove(0, 1);
        }

        String[] words = tmptext.Split(' ');
        StringBuilder header = new StringBuilder("");

        header.Append(words[0]);
        for (int i = 1; i < Math.Min(2, words.Length); i++)
        {
            header.Append(' ' + words[i]);
        }

        return String.Format("{0}_{1}.{2}", header, DateTime.Now, type);
    }

    /// <summary>
    /// Static methode for Writing files to given Storage Path
    /// </summary>
    /// <param name="filePath">Type:<see cref="String"/>; Path to File ie Dir+filename </param>
    /// <param name="text">Type:<see cref="String"/>; File Content </param>
    /// <returns></returns>
    public static bool Write(String filePath , String text)
    {
        if (!File.Exists(filePath))
            return false;

        using (var sw = new StreamWriter(filePath, true, Encoding.UTF8))
        {
            sw.Write(text);
            sw.Flush();
            sw.Close();
        }

        return true;
    }

    public static String ParseText(IList<String> text)
    {
        return text.ToString();
    }

    public static String ParseCmd(String text, IList<String> cmd)
    {
        StringBuilder retCmd = new StringBuilder();
        String FirstCmd = cmd[0];

        switch (FirstCmd)
        {
            case Commands.Bullet:
                retCmd.AppendLine("\u2022 Bullet");
                prvTextIsCmd = true;
                break;
            default:
                prvTextIsCmd = false;
                break;
        }

        return text + retCmd;
    }
}