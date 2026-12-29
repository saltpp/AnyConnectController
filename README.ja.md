
# AnnyConnectController

[English README](README.md)

## 概要
- １クリックで、Cisco Secure Client（旧 Cisco AnyConnect Secure Mobility Client）に自動で PIN を入力するツールです

- Cisco Secure Client 5.1.9（日本語 UI）で動作を確認しています。旧 AnyConnect には対応していません

- PIN は Data Protection API (DPAPI) で暗号化して保存しています

- PIN ではなく Password を使う場合（がある？）の場合の挙動は未確認です


## インストール方法
- https://github.com/saltpp/AnyConnectController/releases から zip ファイルをダウンロードして解凍してください
- AnyConnectController.exe と AnyConnectController.exe.Config を任意のディレクトリに置いてください


## アンインストール方法
- AnyConnectController.exe と AnyConnectController.exe.Config を削除してください
- レジストリは使用してないです


## 使用方法
- 起動して、PIN を入力して、Connect ボタンを押すだけです。PIN は保存されるので楽になります。


## 開発メモ
- Cisco Secure Client の PATH は環境毎に違うかもしれません、その場合は Constants class の FULL_PATH_SECURE_CLIENT を修正して、ビルドし直してください

- ウィンドウやボタンの検索には、Secure Client の日本語 UI の表示名（「Ciscoセキュアクライアント」「接続」「切断」など）を使っています。英語 UI など表示名が違う環境では、Constants class の CAPTION_* を修正して、ビルドし直してください

- CLI の vpncli.exe が用意されてて、コマンドラインからは自動で PIN を入力して接続・切断は可能です。が、Cisco Secure Client の GUI が起動していると、接続はできないので、GUI を叩くのを作ってみました。

    - in.txt に Username と PIN を書いて、
      ```
      Username
      PIN
      ```
      以下で接続
      ```
      vpncli.exe -s connect <server> < in.txt
      ```
      以下で切断
      ```
      vpncli.exe disconnect
      ```
 

## History
- Ver.1.1.0
  - Cisco Secure Client に対応（5.1.9、日本語 UI で確認）。旧 AnyConnect は非対応
  - PIN 入力ダイアログを最大約3分待つように変更
- Ver.1.0.0
  - 最初のリリース


## ライセンス
- MIT

## その他
- [寄付](https://www.buymeacoffee.com/saltpp)