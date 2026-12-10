using LabelingConsole.Domain;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelingConsole.Infrastructure.Printer
{
    public static class ZplTemplateRenderer
    {
        public static string RenderWeighingLabel(Weighing weighing)
        {
            string weight = weighing.Weight.ToString("0.###", CultureInfo.InvariantCulture);
            string date = weighing.WeighedAt.ToString("yyyy-MM-dd HH:mm:ss");

            var sb = new StringBuilder();
            sb.AppendLine("^XA");
            sb.AppendLine("^PW480");
            sb.AppendLine("^LL300");
            sb.AppendLine("^FO20,20^A0N,35,35^FDWaga: " + weight + " KG^FS");
            sb.AppendLine("^FO20,70^A0N,28,28^FDFormat ID: " + weighing.LabelFormatId + "^FS");
            sb.AppendLine("^FO20,110^A0N,24,24^FD" + date + "^FS");
            sb.AppendLine("^XZ");
            return sb.ToString();
        }
    }
}
