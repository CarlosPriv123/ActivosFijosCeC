using Serilog.Core;
using Serilog.Events;

namespace ControlActivosFijosCec
{
    public class RichTextBoxSink : ILogEventSink
    {
        private readonly RichTextBox _output;

        public RichTextBoxSink(RichTextBox output)
        {
            _output = output;
        }

        public void Emit(LogEvent logEvent)
        {
            var message = logEvent.RenderMessage();
            var formatted = $"[{logEvent.Timestamp:HH:mm:ss}] {logEvent.Level}: {message}{Environment.NewLine}";

            _output.Invoke(() => _output.AppendText(formatted));
        }
    }
}
