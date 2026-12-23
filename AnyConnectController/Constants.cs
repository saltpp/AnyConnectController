using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnyConnectController
{
    internal static class Constants
    {
        // Cisco Secure Client (confirmed with Secure Client 5.1.9, Japanese UI)
        public const string FULL_PATH_SECURE_CLIENT = @"C:\Program Files (x86)\Cisco\Cisco Secure Client\UI\csc_ui.exe";

        // Window / button captions of Cisco Secure Client (Japanese UI)
        public const string CAPTION_MAIN_WINDOW = "Ciscoセキュアクライアント";
        public const string CAPTION_PASSWORD_DIALOG_PREFIX = "Ciscoセキュアクライアント |";   // followed by " <server>"
        public const string CAPTION_BUTTON_CONNECT = "接続";
        public const string CAPTION_BUTTON_DISCONNECT = "切断";
        public const string CAPTION_BUTTON_OK = "OK";

        // Keys for App.config
        public const string KEY_PASSWORD = "Password";
        public const string KEY_WINDOW_POS_X = "WindowPosX";
        public const string KEY_WINDOW_POS_Y = "WindowPosY";
        public const string KEY_ALWAYS_ON_TOP = "AlwaysOnTop";
    }
}
