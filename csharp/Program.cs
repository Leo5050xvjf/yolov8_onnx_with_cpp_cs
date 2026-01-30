using System;
using System.IO;
using System.Runtime.InteropServices;

namespace YoloApp
{
    class Program
    {
        // 匯入 C++ 函式
        [DllImport("yolov8_ort.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr CreatePredictor(string modelPath, bool isGPU);

        [DllImport("yolov8_ort.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern bool DetectAndSave(IntPtr predictor, string imagePath, string savePath, string classNamesPath);

        [DllImport("yolov8_ort.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern void ReleasePredictor(IntPtr predictor);

        static void Main(string[] args)
        {
            // 設定路徑
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string modelPath = Path.Combine(baseDir, "yolov8m.onnx");
            string namesPath = Path.Combine(baseDir, "coco.names"); // 請確保這檔案也在 net8.0 下
            string inputDir = Path.Combine(baseDir, "images");
            string outputDir = Path.Combine(baseDir, "output");

            // 確保輸出目錄存在
            if (!Directory.Exists(outputDir)) Directory.CreateDirectory(outputDir);

            if (!File.Exists(namesPath))
            {
                Console.WriteLine($"錯誤：找不到類別定義檔 {namesPath}");
                return;
            }

            Console.WriteLine("正在初始化 YOLO 引擎 (GPU)...");
            IntPtr predictor = CreatePredictor(modelPath, true);

            if (predictor == IntPtr.Zero)
            {
                Console.WriteLine("模型載入失敗！");
                return;
            }

            // 搜尋 images 資料夾下的所有圖片
            string[] imageFiles = Directory.GetFiles(inputDir, "*.*", SearchOption.TopDirectoryOnly);
            int successCount = 0;

            foreach (string imgPath in imageFiles)
            {
                string ext = Path.GetExtension(imgPath).ToLower();
                if (ext != ".jpg" && ext != ".png" && ext != ".jpeg") continue;

                string fileName = Path.GetFileName(imgPath);
                string savePath = Path.Combine(outputDir, "res_" + fileName);

                Console.Write($"正在處理: {fileName} ... ");

                // 呼叫 C++ 進行全套處理
                bool success = DetectAndSave(predictor, imgPath, savePath, namesPath);

                if (success)
                {
                    Console.WriteLine("成功並已存檔。");
                    successCount++;
                }
                else
                {
                    Console.WriteLine("失敗。");
                }
            }

            Console.WriteLine($"\n處理完畢！成功處理 {successCount} 張影像。結果存放於: {outputDir}");

            // 釋放資源
            ReleasePredictor(predictor);
        }
    }
}