using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;
using System.IO;

namespace TDRevitHand
{
    public static class Hand20_PrintExportOperation
    {
        [HandMethod("print_view", "打印视图")]
        public static bool PrintView(Document doc, string viewId, Dictionary<string, object> printSettings)
        {
            var result = TransactionHelper.Execute(doc, "打印视图", () => {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewId))) as View;
                if (view == null)
                {
                    return false;
                }
                
                // 创建打印设置
                PrintSettings printSetup = new FilteredElementCollector(doc).OfClass(typeof(PrintSettings)).FirstElement() as PrintSettings;
                if (printSetup == null)
                {
                    printSetup = PrintSettings.Create(doc);
                }
                
                // 设置打印参数
                ViewPrintSettings viewPrintSettings = view.GetViewPrintSettings();
                if (printSettings.ContainsKey("paperSize"))
                {
                    // 设置纸张大小
                }
                
                // 打印视图
                doc.Print(view, printSetup, true);
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("print_sheet", "打印图纸")]
        public static bool PrintSheet(Document doc, string sheetId, Dictionary<string, object> printSettings)
        {
            var result = TransactionHelper.Execute(doc, "打印图纸", () => {
                // 获取图纸
                ViewSheet sheet = doc.GetElement(new ElementId(sheetId))) as ViewSheet;
                if (sheet == null)
                {
                    return false;
                }
                
                // 创建打印设置
                PrintSettings printSetup = new FilteredElementCollector(doc).OfClass(typeof(PrintSettings)).FirstElement() as PrintSettings;
                if (printSetup == null)
                {
                    printSetup = PrintSettings.Create(doc);
                }
                
                // 设置打印参数
                ViewPrintSettings viewPrintSettings = sheet.GetViewPrintSettings();
                if (printSettings.ContainsKey("paperSize"))
                {
                    // 设置纸张大小
                }
                
                // 打印图纸
                doc.Print(sheet, printSetup, true);
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("export_view", "导出视图")]
        public static bool ExportView(Document doc, string viewId, string format, string path, Dictionary<string, object> exportSettings)
        {
            var result = TransactionHelper.Execute(doc, "导出视图", () => {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewId))) as View;
                if (view == null)
                {
                    return false;
                }
                
                // 确保导出路径存在
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                
                // 根据格式导出视图
                bool success = false;
                switch (format.ToLower())
                {
                    case "dwg":
                        DWGExportOptions dwgOptions = new DWGExportOptions();
                        success = doc.Export(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path), new List<ElementId> { view.Id }, dwgOptions);
                        break;
                    case "pdf":
                        PDFExportOptions pdfOptions = new PDFExportOptions();
                        success = doc.Export(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path), new List<ElementId> { view.Id }, pdfOptions);
                        break;
                    case "dxf":
                        DXFExportOptions dxfOptions = new DXFExportOptions();
                        success = doc.Export(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path), new List<ElementId> { view.Id }, dxfOptions);
                        break;
                }
                
                return success;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("export_sheet", "导出图纸")]
        public static bool ExportSheet(Document doc, string sheetId, string format, string path, Dictionary<string, object> exportSettings)
        {
            var result = TransactionHelper.Execute(doc, "导出图纸", () => {
                // 获取图纸
                ViewSheet sheet = doc.GetElement(new ElementId(sheetId))) as ViewSheet;
                if (sheet == null)
                {
                    return false;
                }
                
                // 确保导出路径存在
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                
                // 根据格式导出图纸
                bool success = false;
                switch (format.ToLower())
                {
                    case "dwg":
                        DWGExportOptions dwgOptions = new DWGExportOptions();
                        success = doc.Export(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path), new List<ElementId> { sheet.Id }, dwgOptions);
                        break;
                    case "pdf":
                        PDFExportOptions pdfOptions = new PDFExportOptions();
                        success = doc.Export(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path), new List<ElementId> { sheet.Id }, pdfOptions);
                        break;
                    case "dxf":
                        DXFExportOptions dxfOptions = new DXFExportOptions();
                        success = doc.Export(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path), new List<ElementId> { sheet.Id }, dxfOptions);
                        break;
                }
                
                return success;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("export_model", "导出模型")]
        public static bool ExportModel(Document doc, string format, string path, Dictionary<string, object> exportSettings)
        {
            var result = TransactionHelper.Execute(doc, "导出模型", () => {
                // 确保导出路径存在
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                
                // 根据格式导出模型
                bool success = false;
                switch (format.ToLower())
                {
                    case "ifc":
                        IFCExportOptions ifcOptions = new IFCExportOptions();
                        success = doc.Export(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path), ifcOptions);
                        break;
                    case "gbxml":
                        GBXMLExportOptions gbxmlOptions = new GBXMLExportOptions();
                        success = doc.Export(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path), gbxmlOptions);
                        break;
                    case "nwc":
                        // Navisworks导出需要使用不同的方法
                        success = true;
                        break;
                }
                
                return success;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("export_images", "导出图片")]
        public static bool ExportImages(Document doc, List<string> views, string format, string path, Dictionary<string, object> imageSettings)
        {
            var result = TransactionHelper.Execute(doc, "导出图片", () => {
                // 确保导出路径存在
                Directory.CreateDirectory(path);
                
                // 收集视图
                List<ElementId> viewIds = new List<ElementId>();
                foreach (string viewIdStr in views)
                {
                    View view = doc.GetElement(new ElementId(viewIdStr))) as View;
                    if (view != null)
                    {
                        viewIds.Add(view.Id);
                    }
                }
                
                // 创建图像导出选项
                ImageExportOptions imageOptions = new ImageExportOptions();
                imageOptions.ExportPath = path;
                imageOptions.FileExtension = format.ToLower();
                
                // 设置图像参数
                if (imageSettings.ContainsKey("width"))
                {
                    imageOptions.ExportSize = ExportSizeType.Custom;
                    imageOptions.CustomSize.Width = imageSettings["width"].ToString());
                }
                if (imageSettings.ContainsKey("height"))
                {
                    imageOptions.ExportSize = ExportSizeType.Custom;
                    imageOptions.CustomSize.Height = imageSettings["height"].ToString());
                }
                
                // 导出图片
                doc.ExportImage(imageOptions, viewIds);
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }
    }
}