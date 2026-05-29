using System;
using System.Collections.Generic;
using System.Linq;
using Emgu.CV;
using Emgu.CV.Dnn;
using Emgu.CV.Structure;
using Emgu.CV.Util;

namespace Vision_Por_Computadora_EMGU
{
    /// <summary>
    /// YOLO (You Only Look Once) based object detector for vehicle detection.
    /// Supports YOLOv4 and YOLOv5 models via OpenCV DNN module.
    /// </summary>
    public class YoloDetector : IDisposable
    {
        private Net? _net;
        private string? _modelPath;
        private string? _configPath;
        private string? _namesPath;
        private List<string> _classNames = new();
        private bool _disposed = false;

        // Detection parameters
        private float _confidenceThreshold = 0.45f;
        private float _nmsThreshold = 0.4f;
        private int _inputWidth = 416;
        private int _inputHeight = 416;

        /// <summary>
        /// Gets whether the detector is loaded and ready to use.
        /// </summary>
        public bool IsLoaded => _net != null && !_disposed;

        /// <summary>
        /// Gets or sets the confidence threshold (0.0-1.0). Default is 0.45.
        /// </summary>
        public float ConfidenceThreshold
        {
            get => _confidenceThreshold;
            set => _confidenceThreshold = Math.Clamp(value, 0.0f, 1.0f);
        }

        /// <summary>
        /// Gets or sets the NMS (Non-Maximum Suppression) threshold (0.0-1.0). Default is 0.4.
        /// </summary>
        public float NmsThreshold
        {
            get => _nmsThreshold;
            set => _nmsThreshold = Math.Clamp(value, 0.0f, 1.0f);
        }

        /// <summary>
        /// Loads a YOLO model from files.
        /// </summary>
        /// <param name="weightsPath">Path to the .weights file</param>
        /// <param name="configPath">Path to the .cfg file</param>
        /// <param name="namesPath">Path to the .names file (optional)</param>
        /// <returns>True if loaded successfully, false otherwise</returns>
        public bool LoadModel(string weightsPath, string configPath, string? namesPath = null)
        {
            try
            {
                if (!File.Exists(weightsPath))
                {
                    System.Diagnostics.Debug.WriteLine($"Model file not found: {weightsPath}");
                    return false;
                }

                if (!File.Exists(configPath))
                {
                    System.Diagnostics.Debug.WriteLine($"Config file not found: {configPath}");
                    return false;
                }

                _modelPath = weightsPath;
                _configPath = configPath;
                _namesPath = namesPath;

                // Load class names if provided
                if (!string.IsNullOrEmpty(namesPath) && File.Exists(namesPath))
                {
                    _classNames = File.ReadAllLines(namesPath).ToList();
                }

                // Load YOLO model using DarkNet format
                _net = DnnInvoke.ReadNetFromDarknet(configPath, weightsPath);

                if (_net == null)
                {
                    System.Diagnostics.Debug.WriteLine("Failed to load neural network");
                    return false;
                }

                System.Diagnostics.Debug.WriteLine($"YOLO Model loaded successfully. Classes: {_classNames.Count}");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading YOLO model: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Detects objects in the given image.
        /// </summary>
        /// <param name="image">Input image</param>
        /// <returns>List of detected objects with bounding boxes and confidence scores</returns>
        public List<YoloDetection> Detect(Mat image)
        {
            var detections = new List<YoloDetection>();

            if (_net == null || image == null || image.IsEmpty)
            {
                return detections;
            }

            try
            {
                // Prepare blob from image
                Mat blob = DnnInvoke.BlobFromImage(image, 1.0 / 255.0, 
                    new System.Drawing.Size(_inputWidth, _inputHeight),
                    new MCvScalar(0, 0, 0), swapRB: true, crop: false);

                _net.SetInput(blob);

                // Forward pass through network
                Mat output = _net.Forward();

                // Process detection outputs
                int imageWidth = image.Width;
                int imageHeight = image.Height;

                var classIds = new List<int>();
                var confidences = new List<float>();
                var boxes = new List<System.Drawing.Rectangle>();

                // Parse YOLO output
                if (output != null && !output.IsEmpty)
                {
                    unsafe
                    {
                        float* ptr = (float*)output.DataPointer;

                        for (int i = 0; i < output.Rows; i++)
                        {
                            float confidence = ptr[4];

                            // Find the class with maximum confidence
                            float maxClassScore = 0;
                            int maxClassId = 0;

                            for (int j = 5; j < output.Cols; j++)
                            {
                                if (ptr[j] > maxClassScore)
                                {
                                    maxClassScore = ptr[j];
                                    maxClassId = j - 5;
                                }
                            }

                            float detectionConfidence = confidence * maxClassScore;

                            if (detectionConfidence > _confidenceThreshold)
                            {
                                // Get coordinates (normalized)
                                float cx = ptr[0] * imageWidth;
                                float cy = ptr[1] * imageHeight;
                                float w = ptr[2] * imageWidth;
                                float h = ptr[3] * imageHeight;

                                // Convert to rectangle bounds
                                int left = (int)Math.Max(0, cx - w / 2);
                                int top = (int)Math.Max(0, cy - h / 2);
                                int width = (int)Math.Min(imageWidth - left, w);
                                int height = (int)Math.Min(imageHeight - top, h);

                                classIds.Add(maxClassId);
                                confidences.Add(detectionConfidence);
                                boxes.Add(new System.Drawing.Rectangle(left, top, width, height));
                            }

                            ptr += output.Cols;
                        }
                    }
                }

                // Apply Non-Maximum Suppression
                VectorOfInt indices = new();
                DnnInvoke.NMSBoxes(boxes.ToArray(), confidences.ToArray(), 
                    _confidenceThreshold, _nmsThreshold, indices);

                // Create final detections list
                for (int i = 0; i < indices.Size; i++)
                {
                    int idx = indices[i];
                    string className = classIds[idx] < _classNames.Count
                        ? _classNames[classIds[idx]]
                        : $"Class {classIds[idx]}";

                    detections.Add(new YoloDetection
                    {
                        ClassId = classIds[idx],
                        ClassName = className,
                        Confidence = confidences[idx],
                        Rectangle = boxes[idx]
                    });
                }

                indices.Dispose();
                blob.Dispose();
                output?.Dispose();

                System.Diagnostics.Debug.WriteLine($"YOLO Detection: Found {detections.Count} objects");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error during YOLO detection: {ex.Message}");
            }

            return detections;
        }

        /// <summary>
        /// Detects vehicles specifically (filters YOLO detections for vehicle classes).
        /// </summary>
        public List<YoloDetection> DetectVehicles(Mat image)
        {
            var allDetections = Detect(image);
            var vehicleDetections = new List<YoloDetection>();

            // Common COCO dataset vehicle class names (adjust based on your model)
            var vehicleClasses = new[] { "car", "truck", "bus", "motorcycle", "bicycle", "vehicle" };

            foreach (var detection in allDetections)
            {
                if (vehicleClasses.Any(v => detection.ClassName.ToLower().Contains(v)))
                {
                    vehicleDetections.Add(detection);
                }
            }

            System.Diagnostics.Debug.WriteLine($"Vehicle Detection: Found {vehicleDetections.Count} vehicles out of {allDetections.Count} total detections");
            return vehicleDetections;
        }

        public void Dispose()
        {
            if (_disposed) return;

            try
            {
                _net?.Dispose();
                _net = null;
                _disposed = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error disposing YoloDetector: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Represents a detected object from YOLO.
    /// </summary>
    public class YoloDetection
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public float Confidence { get; set; }
        public System.Drawing.Rectangle Rectangle { get; set; }
    }
}
