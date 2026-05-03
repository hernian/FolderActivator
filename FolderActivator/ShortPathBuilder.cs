using System;
using System.Collections.Generic;
using System.Text;

namespace FolderActivator
{
    internal class ShortPathBuilder : IDisposable
    {
        private const string TRUNCATED_SEGMENT = "…";

        public int MaxWidth { get; private set; }
        private readonly Control _control;
        private readonly int _maxWidth;
        private readonly Font _font;
        private readonly Graphics _g;
        private bool disposedValue;

        public ShortPathBuilder(Control control, int maxWidth)
        {
            _control = control;
            _maxWidth = maxWidth;
            _font = control.Font;
            _g = _control.CreateGraphics();
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    _g?.Dispose();
                }

                disposedValue = true;
            }
        }

        // // TODO: 'Dispose(bool disposing)' にアンマネージド リソースを解放するコードが含まれる場合にのみ、ファイナライザーをオーバーライドします
        // ~ShortPathBuilder()
        // {
        //     // このコードを変更しないでください。クリーンアップ コードを 'Dispose(bool disposing)' メソッドに記述します
        //     Dispose(disposing: false);
        // }

        public void Dispose()
        {
            // このコードを変更しないでください。クリーンアップ コードを 'Dispose(bool disposing)' メソッドに記述します
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        public string GetShortName(IReadOnlyList<string> pathSegments)
        {
            if (pathSegments == null || pathSegments.Count == 0)
                return string.Empty;

            if (pathSegments.Count == 1)
                return pathSegments[0];

            // 置き換え可能なインデックスのリスト (1から最後の1つ前まで)
            var replaceableIndices = new List<int>();
            for (int i = 1; i < pathSegments.Count - 1; i++)
            {
                replaceableIndices.Add(i);
            }

            // 現在の状態を保持する配列
            var segments = new string[pathSegments.Count];
            for (int i = 0; i < pathSegments.Count; i++)
            {
                segments[i] = pathSegments[i];
            }

            // 文字列幅が_maxWidth以下になるまで要素を"…"に置き換える
            var width = 0f;
            foreach (var index in replaceableIndices)
            {
                var currentPath = string.Join("\\", segments);
                width = _g.MeasureString(currentPath, _font).Width;

                if (width <= _maxWidth)
                {
                    break;
                }

                // 現在のインデックスを省略名に置き換える
                segments[index] = TRUNCATED_SEGMENT;
            }
            // widthを切り上げてintにし、最大値を保持する。
            this.MaxWidth = Math.Max((int)Math.Ceiling(width), this.MaxWidth);

            return string.Join("\\", segments);
        }
    }
}
