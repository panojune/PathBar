using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.VisualStudio.PlatformUI;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace PathBar
{
    internal sealed class PathBarMargin : DockPanel, IWpfTextViewMargin
    {
        public const string MarginName = "PathBar";

        private readonly IWpfTextView _textView;
        private readonly TextBox _label;
        private bool _isDisposed;
        private string? _filePath;
        private ITextDocument? _document;

        public PathBarMargin(IWpfTextView textView)
        {
            _textView = textView;

            _label = new TextBox
            {
                Padding = new Thickness(6, 2, 6, 2),
                VerticalContentAlignment = VerticalAlignment.Center,
                IsReadOnly = true,
                IsReadOnlyCaretVisible = false,
                BorderThickness = new Thickness(0),
                Background = Brushes.Transparent,
                ContextMenu = null,
                ToolTip = "Double-Click: Open in Explorer\nCtrl+Right-Click: Copy full path\nRight-Click: Copy file name"
            };

            ClipToBounds = true;
            Height = 20;
            SetResourceReference(BackgroundProperty, EnvironmentColors.ScrollBarBackgroundBrushKey);
            _label.SetResourceReference(Control.ForegroundProperty, EnvironmentColors.PanelHyperlinkBrushKey);

            Children.Add(_label);

            _label.MouseRightButtonUp += OnRightClick;
            _label.MouseDoubleClick += OnDoubleClick;

            if (_textView.TextBuffer.Properties.TryGetProperty(typeof(ITextDocument), out ITextDocument document))
            {
                _document = document;
                _document.FileActionOccurred += OnFileActionOccurred;
                _filePath = _document.FilePath;
            }

            UpdateLabel();
            _textView.Closed += OnTextViewClosed;
        }

        private void OnFileActionOccurred(object sender, TextDocumentFileActionEventArgs e)
        {
            if (e.FileActionType == FileActionTypes.DocumentRenamed)
            {
                _filePath = e.FilePath;
                UpdateLabel();
            }
        }

        private void OnTextViewClosed(object sender, EventArgs e)
        {
            Dispose();
        }

        private void UpdateLabel()
        {
            _label.Text = string.IsNullOrEmpty(_filePath) ? "(unsaved)" : _filePath;
        }

        private void OnDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (string.IsNullOrEmpty(_filePath) || !File.Exists(_filePath))
                return;

            try
            {
                Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + _filePath + "\"")
                {
                    UseShellExecute = true
                });
                e.Handled = true;
            }
            catch
            {
                // ignore
            }
        }

        private void OnRightClick(object sender, MouseButtonEventArgs e)
        {
            if (string.IsNullOrEmpty(_filePath))
                return;

            try
            {
                bool copyFullPath = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
                Clipboard.SetText(copyFullPath ? _filePath : Path.GetFileName(_filePath));
                e.Handled = true;
            }
            catch
            {
                // ignore
            }
        }

        public FrameworkElement VisualElement
        {
            get
            {
                ThrowIfDisposed();
                return this;
            }
        }

        public double MarginSize
        {
            get
            {
                ThrowIfDisposed();
                return ActualHeight;
            }
        }

        public bool Enabled
        {
            get
            {
                ThrowIfDisposed();
                return true;
            }
        }

        public ITextViewMargin? GetTextViewMargin(string marginName)
        {
            return string.Equals(marginName, MarginName, StringComparison.OrdinalIgnoreCase) ? this : null;
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _label.MouseRightButtonUp -= OnRightClick;
            _label.MouseDoubleClick -= OnDoubleClick;
            if (_document != null)
            {
                _document.FileActionOccurred -= OnFileActionOccurred;
            }
            _textView.Closed -= OnTextViewClosed;
            _isDisposed = true;
            GC.SuppressFinalize(this);
        }

        private void ThrowIfDisposed()
        {
            if (_isDisposed)
                throw new ObjectDisposedException(MarginName);
        }
    }
}
