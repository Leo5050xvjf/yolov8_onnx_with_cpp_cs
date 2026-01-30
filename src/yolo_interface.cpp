#include <iostream>
#include <vector>
#include <string>
#include <opencv2/opencv.hpp>
#include "yolov8Predictor.h"
#include "utils.h"

#ifdef _WIN32
    #define DLL_EXPORT __declspec(dllexport)
#else
    #define DLL_EXPORT
#endif

extern "C" {
    // 建立引擎
    DLL_EXPORT YOLOPredictor* CreatePredictor(const char* modelPath, bool isGPU) {
        try {
            // 使用 conf=0.4, iou=0.4, mask=0.5
            return new YOLOPredictor(modelPath, isGPU, 0.4f, 0.4f, 0.5f);
        } catch (...) {
            return nullptr;
        }
    }

    // 讀圖 -> 推理 -> 畫圖 -> 存檔
    DLL_EXPORT bool DetectAndSave(YOLOPredictor* predictor, const char* imagePath, const char* savePath, const char* classNamesPath) {
        if (!predictor) return false;

        try {
            // 1. 載入類別名稱 (來自 utils.cpp)
            std::vector<std::string> classNames = utils::loadNames(classNamesPath);
            if (classNames.empty()) return false;

            // 2. 讀取影像
            cv::Mat image = cv::imread(imagePath);
            if (image.empty()) return false;

            // 3. 執行推理
            std::vector<Yolov8Result> result = predictor->predict(image);

            // 4. 繪製框與標籤 (來自 utils.cpp)
            utils::visualizeDetection(image, result, classNames);

            // 5. 儲存結果
            return cv::imwrite(savePath, image);
        } catch (...) {
            return false;
        }
    }

    // 釋放記憶體
    DLL_EXPORT void ReleasePredictor(YOLOPredictor* predictor) {
        if (predictor) delete predictor;
    }
}