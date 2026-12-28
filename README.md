# AnnyConnectController
[Japanese README](README.ja.md)

## About
- This is a tool to automatically input the PIN for Cisco Secure Client (formerly Cisco AnyConnect Secure Mobility Client) with just one click.

- Tested with Cisco Secure Client 5.1.9 (Japanese UI). The old AnyConnect client is no longer supported.

- The PIN is encrypted and saved using Data Protection API (DPAPI).


## Installation
- Download the zip file from https://github.com/saltpp/AnyConnectController/releases and then extract it
- Place AnyConnectController.exe and AnyConnectController.exe.Config in any directory.


## Uninstallation
- Remove AnyConnectController.exe and AnyConnectController.exe.Config.
- No registry entries are used.


## Usage
- Start the tool, enter the PIN, and press the Connect button. The PIN will be saved for easier access.


## Development notes
- The PATH of Cisco Secure Client may vary depending on the environment. If that's the case, modify FULL_PATH_SECURE_CLIENT in Constants class, then rebuild the project.

- Windows and buttons are found by the captions of the Japanese UI of Secure Client (e.g. "Ciscoセキュアクライアント", "接続", "切断"). If your UI language is different (e.g. English), modify CAPTION_* in Constants class, then rebuild the project.

- The CLI command (vpncli.exe) is available and can automatically input the PIN for connection via the command line. However, when the Cisco Secure Client GUI is running, connection is not possible. So I made this tool to input the PIN to the GUI.
  - Write Username + CR/LF and PIN in in.txt
    ```
    Username
    PIN
    ```
    then connect with the following command:
    ```
    vpncli.exe -s connect <server> < in.txt
    ```
    Disconnect with the following command:
    ```
    vpncli.exe disconnect
    ```
## History
- Ver.1.1.0
  - Support Cisco Secure Client (tested with 5.1.9, Japanese UI). The old AnyConnect client is no longer supported
  - Wait up to about 3 min for the PIN dialog
- Ver.1.0.0
  - Initial release


## License
- MIT


## Others
- [Buy me a coffee](https://www.buymeacoffee.com/saltpp)