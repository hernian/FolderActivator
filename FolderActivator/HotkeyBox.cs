using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace FolderActivator
{

    /// <summary>
    /// ショートカットキー入力コントロール。
    /// フォーカス中にキーを押すと Keys プロパティに記録され、表示も更新される。
    /// </summary>
    public class HotkeyBox : TextBox
    {
        // ---- フィールド --------------------------------------------------------

        private Keys _hotkey = Keys.None;

        // ---- プロパティ --------------------------------------------------------

        /// <summary>現在設定されているショートカットキー。</summary>
        [Category("Behavior")]
        [Description("設定されているショートカットキー。Keys 列挙体の組み合わせ。")]
        [DefaultValue(Keys.None)]
        public Keys Hotkey
        {
            get => _hotkey;
            set
            {
                _hotkey = value;
                UpdateDisplay();
                OnHotkeyChanged(EventArgs.Empty);
            }
        }

        /// <summary>修飾キーのみの入力を許可するか（false の場合、修飾キーだけでは確定しない）。</summary>
        [Category("Behavior")]
        [Description("Ctrl/Alt/Shift だけの入力を許可するか。")]
        [DefaultValue(false)]
        public bool AllowModifierOnly { get; set; } = false;

        // ---- イベント ----------------------------------------------------------

        /// <summary>Hotkey が変更されたときに発生する。</summary>
        [Category("Action")]
        [Description("ショートカットキーが変更されたときに発生する。")]
        public event EventHandler? HotkeyChanged;

        protected virtual void OnHotkeyChanged(EventArgs e)
            => HotkeyChanged?.Invoke(this, e);

        // ---- コンストラクタ ----------------------------------------------------

        public HotkeyBox()
        {
            // 読み取り専用風にしつつ IME を無効化
            ReadOnly = true;
            ShortcutsEnabled = false;
            ImeMode = ImeMode.Disable;
            BackColor = SystemColors.Window;
            Text = "（未設定）";
        }

        // ---- オーバーライド ----------------------------------------------------

        protected override bool IsInputKey(Keys keyData)
        {
            // Tab/方向キーも含めすべて自前で処理するため true を返す
            return true;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            e.SuppressKeyPress = true;  // ビープ音抑制

            // 修飾キーのみが押された段階では確定しない
            bool isModifierOnly =
                e.KeyCode == Keys.ControlKey ||
                e.KeyCode == Keys.ShiftKey ||
                e.KeyCode == Keys.Menu ||      // Alt
                e.KeyCode == Keys.LWin ||
                e.KeyCode == Keys.RWin;

            if (isModifierOnly && !AllowModifierOnly)
            {
                // 入力途中のプレビュー表示だけ更新する
                Text = BuildDisplayText(e.Modifiers, Keys.None) + " ...";
                return;
            }

            // Escape → クリア
            if (e.KeyCode == Keys.Escape && e.Modifiers == Keys.None)
            {
                Hotkey = Keys.None;
                return;
            }

            // Back → クリア
            if (e.KeyCode == Keys.Back && e.Modifiers == Keys.None)
            {
                Hotkey = Keys.None;
                return;
            }

            Hotkey = e.KeyCode | e.Modifiers;
            base.OnKeyDown(e);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            // 途中のプレビューをリセット（確定済みなら確定テキストを表示）
            UpdateDisplay();
            base.OnKeyUp(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            BackColor = SystemColors.Window;
            if (_hotkey == Keys.None)
                Text = "キーを押してください...";
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            UpdateDisplay();
        }

        // ---- ヘルパー ----------------------------------------------------------

        private void UpdateDisplay()
        {
            Text = _hotkey == Keys.None ? "（未設定）" : BuildDisplayText(
                _hotkey & Keys.Modifiers,
                _hotkey & Keys.KeyCode);
        }

        /// <summary>Keys 値を人間が読みやすい文字列に変換する。</summary>
        private static string BuildDisplayText(Keys modifiers, Keys keyCode)
        {
            var parts = new System.Collections.Generic.List<string>();

            if ((modifiers & Keys.Control) != 0) parts.Add("Ctrl");
            if ((modifiers & Keys.Alt) != 0) parts.Add("Alt");
            if ((modifiers & Keys.Shift) != 0) parts.Add("Shift");

            if (keyCode != Keys.None)
                parts.Add(KeyCodeToString(keyCode));

            return parts.Count == 0 ? "（未設定）" : string.Join(" + ", parts);
        }

        private static string KeyCodeToString(Keys keyCode) => keyCode switch
        {
            Keys.Oemplus => "+",
            Keys.OemMinus => "-",
            Keys.OemPeriod => ".",
            Keys.Oemcomma => ",",
            Keys.OemQuestion => "/",
            Keys.OemOpenBrackets => "[",
            Keys.OemCloseBrackets => "]",
            Keys.Oem5 => "\\",
            Keys.Oemtilde => "`",
            Keys.OemSemicolon => ";",
            Keys.OemQuotes => "'",
            Keys.D0 => "0",
            Keys.D1 => "1",
            Keys.D2 => "2",
            Keys.D3 => "3",
            Keys.D4 => "4",
            Keys.D5 => "5",
            Keys.D6 => "6",
            Keys.D7 => "7",
            Keys.D8 => "8",
            Keys.D9 => "9",
            _ => keyCode.ToString()
        };
    }
}
