# YOLOv8 ONNXRuntime C++ Windows 部署指南

本指南說明如何將**開發環境的 YOLOv8 ONNXRuntime C++ 推理結果**，完整重現並部署到**另一台 Windows 11 設備**。

---

## 1. 必要環境準備

請在**目標電腦**上確認已安裝以下軟體：

- **Visual Studio 2022（或更新版本）**
  - 務必安裝「**使用 C++ 的桌面開發**」工作負載
- **CMake 3.10+**
- **NVIDIA GPU Driver**
  - Blackwell 架構請安裝 NVIDIA 官網最新 **Game Ready** 或 **Studio Driver**
  - 請記住 Python + conda 的環境若已可正確使用GPU, 則相應的 cuda toolkits 應已經包含在其中。若存在則不需至Nvidia 官網重新下載CUDA Toolkits。

---

## 2. 建議資料夾結構

為避免 CMake 路徑解析錯誤，建議使用簡單、固定的目錄結構：

```
C:\Deploy\
├── yolov8_onnxruntime\        # C++ 原始碼
├── opencv\build\             # OpenCV SDK
├── onnxruntime-win-x64-gpu-1.23.2\
├── models\                    # .onnx / .names
```

---

## 3. 編譯步驟（PowerShell）

在 **PowerShell** 中執行：

```powershell
cd C:\Deploy\yolov8_onnxruntime
mkdir build
cd build

cmake .. -A x64 -DONNXRUNTIME_DIR="C:\Users\LeoTsai\Desktop\yolo_onnx\yolov8_onnxruntime\onnxruntime-win-x64-gpu-1.23.2" -DOpenCV_DIR="C:\Users\LeoTsai\Desktop\yolo_onnx\yolov8_onnxruntime\opencv\build\x64\vc16\lib"

cmake --build . --config Release
```

編譯完成後，執行檔位置為：

```
build\Release\yolov8_ort.exe
```

---

## 4. 必要 DLL 配置清單（**非常重要**）

請將以下 **DLL 檔案全部複製到 `yolov8_ort.exe` 同一個資料夾**。

### A. 核心 SDK DLL

來源：ONNXRuntime / OpenCV SDK

- `onnxruntime.dll`
- `onnxruntime_providers_cuda.dll`
- `onnxruntime_providers_shared.dll`
- `opencv_world480.dll`（依實際版本）

---

### B. CUDA / cuDNN DLL（GPU 推理關鍵）

#### 方式一：從 Python（PyTorch）環境複製（推薦）

若該電腦有：

```bash
pip install torch --index-url https://download.pytorch.org/whl/cu12x
```

請至：

```
Lib\site-packages\torch\lib
```

複製以下 DLL：

**CUDA Runtime**
- `cublas64_12.dll`
- `cublasLt64_12.dll`
- `cudart64_12.dll`
- `cufft64_11.dll`
- `curand64_10.dll`
- `cusolver64_11.dll`
- `cusparse64_12.dll`
- `nvJitLink_120_0.dll`

**cuDNN**
- `cudnn64_9.dll`（或 `cudnn64_8.dll`）
- `cudnn_ops64_9.dll`
- `cudnn_cnn64_9.dll`
- 其餘 `cudnn_*.dll`（建議全部複製）

#### 方式二：從 CUDA Toolkit 12.x 安裝目錄

若無 Python 環境，請從：

```
C:\Program Files\NVIDIA GPU Computing Toolkit\CUDA\v12.x\bin
```

手動複製相同 DLL。

---

## 5. 執行推理

在專案根目錄執行：

```powershell
./build/Release/yolov8_ort.exe `
  -m ./models/yolov8m.onnx `
  -i ./Imginput `
  -o ./Imgoutput `
  -c ./models/coco.names `
  -x m --gpu
```

---

## Blackwell 架構特別說明

### DLL 相容性
- Blackwell 架構**向下相容 CUDA 12 家族**
- 若遇到 **Error 126（找不到模組）**：
  - 幾乎一定是 **缺少某個 CUDA Runtime DLL**
  - 最常見缺失：`cublasLt64_12.dll`

### 首次執行延遲
- 第一次使用 `--gpu` 時
- ONNXRuntime 可能進行 **Kernel Compilation**
- 出現數秒～十幾秒延遲屬正常現象

### 模型導出建議
- 建議使用 **ONNX opset >= 17**
- 可獲得較佳效能與 CUDA EP 支援

---

## 常見除錯建議

- 使用 **Dependency Walker / Dependencies.exe** 檢查缺 DLL
- 確認 **Release / Debug DLL 不可混用**
- 確保 **GPU Driver >= CUDA Runtime 最低需求版本**

---

✅ 若此 README 能在第二台電腦成功執行，代表你的 **YOLOv8 ONNXRuntime C++ Windows GPU 部署流程是可重現且可交付的**。






個人筆記:
1. 由於目前(20260130)的專案是在家裡電腦運行，因此 CUDA 相關 dll 可能不兼融公司電腦 GPU。至公司時，先測試純 C++ & ONNX 是否可運行，再去實驗 C# & C++ 專案。
2. 記得將 C++ 編譯好的.dll 放至 csharp 專案。
3. csharp 專案只要運行 dotnet build & dotnet run 即可。
4. C++ 專案則是運行 
  ``cmake .. -A x64 -DONNXRUNTIME_DIR="C:\Users\LeoTsai\Desktop\yolo_onnx\yolov8_onnxruntime\onnxruntime-win-x64-gpu-1.23.2" -DOpenCV_DIR="C:\Users\LeoTsai\Desktop\yolo_onnx\yolov8_onnxruntime\opencv\build\x64\vc16\lib" -> **注意lib路徑要正確**``
  ``cmake --build . --config Release ``
  - 生成 .dll 後要複製到 csharp 專案才能順利執行。
