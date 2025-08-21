using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.Win32;
using System.Drawing;
using System.Drawing.Imaging;

namespace CorrelationAlgorithm
{
    public partial class MainWindow : Window
    {
        private Random random = new Random();
        private double[,]? currentImage1;
        private double[,]? currentImage2;
        private string? image1FilePath;
        private string? image2FilePath;

        public MainWindow()
        {
            try
            {
                InitializeComponent();
                InitializeSliderEvents();
                InitializeDefaultData();
                
                // Add loaded event handler to ensure proper initialization
                this.Loaded += MainWindow_Loaded;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing application: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}", 
                    "Application Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Ensure proper initial state after all controls are loaded
                if (UseFileImagesRadio?.IsChecked == true)
                {
                    if (FileSelectionGroup != null) FileSelectionGroup.IsEnabled = true;
                    if (GeneratedImagesGroup != null) GeneratedImagesGroup.IsEnabled = false;
                }
                else if (UseGeneratedImagesRadio?.IsChecked == true)
                {
                    if (FileSelectionGroup != null) FileSelectionGroup.IsEnabled = false;
                    if (GeneratedImagesGroup != null) GeneratedImagesGroup.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in window loaded event: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void InitializeSliderEvents()
        {
            try
            {
                ConcentrationA.ValueChanged += (s, e) => ConcentrationALabel.Text = $"{e.NewValue:F1} ?M";
                ConcentrationB.ValueChanged += (s, e) => ConcentrationBLabel.Text = $"{e.NewValue:F1} ?M";
                NoiseA.ValueChanged += (s, e) => NoiseALabel.Text = $"{e.NewValue:F1}";
                NoiseB.ValueChanged += (s, e) => NoiseBLabel.Text = $"{e.NewValue:F1}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error setting up slider events: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void InitializeDefaultData()
        {
            try
            {
                if (DatasetComboBox != null && DatasetComboBox.Items.Count > 0)
                {
                    DatasetComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error setting default data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #region Image Processing

        private void ImageSourceChanged(object sender, RoutedEventArgs e)
        {
            try
            {
                // Check if all required controls are initialized
                if (UseFileImagesRadio == null || FileSelectionGroup == null || GeneratedImagesGroup == null)
                    return;

                bool useFiles = UseFileImagesRadio.IsChecked == true;
                FileSelectionGroup.IsEnabled = useFiles;
                GeneratedImagesGroup.IsEnabled = !useFiles;
                
                // Clear current images when switching modes (only if not during initialization)
                if (IsLoaded)
                {
                    currentImage1 = null;
                    currentImage2 = null;
                    ClearImagePreviews();
                    ResetCorrelationResults();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error changing image source: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SelectImage1_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select Image 1",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.tiff;*.tif|All Files|*.*",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    image1FilePath = dialog.FileName;
                    Image1PathTextBox.Text = System.IO.Path.GetFileName(image1FilePath);
                    currentImage1 = LoadImageAsGrayscaleArray(image1FilePath);
                    DrawImageOnCanvas(currentImage1, Image1Canvas, Colors.Blue);
                    
                    // Reset correlation results when new image is loaded
                    ResetCorrelationResults();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image 1: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SelectImage2_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select Image 2",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.tiff;*.tif|All Files|*.*",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    image2FilePath = dialog.FileName;
                    Image2PathTextBox.Text = System.IO.Path.GetFileName(image2FilePath);
                    currentImage2 = LoadImageAsGrayscaleArray(image2FilePath);
                    DrawImageOnCanvas(currentImage2, Image2Canvas, Colors.Green);
                    
                    // Reset correlation results when new image is loaded
                    ResetCorrelationResults();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image 2: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private double[,] LoadImageAsGrayscaleArray(string filePath)
        {
            using var bitmap = new Bitmap(filePath);
            
            // Resize image if it's too large (for performance)
            int maxSize = 200;
            int width = bitmap.Width;
            int height = bitmap.Height;
            
            if (width > maxSize || height > maxSize)
            {
                double scale = Math.Min((double)maxSize / width, (double)maxSize / height);
                width = (int)(width * scale);
                height = (int)(height * scale);
            }
            
            using var resizedBitmap = new Bitmap(bitmap, width, height);
            var imageArray = new double[width, height];
            
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    var pixel = resizedBitmap.GetPixel(x, y);
                    // Convert to grayscale using standard luminance formula
                    double grayscale = 0.299 * pixel.R + 0.587 * pixel.G + 0.114 * pixel.B;
                    imageArray[x, y] = grayscale / 255.0; // Normalize to 0-1
                }
            }
            
            return imageArray;
        }

        private void GenerateNoise_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                currentImage1 = GenerateRandomImage(50, 50);
                currentImage2 = GenerateRandomImage(50, 50);
                
                DrawImageOnCanvas(currentImage1, Image1Canvas, Colors.Blue);
                DrawImageOnCanvas(currentImage2, Image2Canvas, Colors.Green);
                
                ResetCorrelationResults();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating noise images: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GeneratePattern_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                currentImage1 = GeneratePatternImage(50, 50, PatternType.Diagonal);
                currentImage2 = GeneratePatternImage(50, 50, PatternType.Diagonal, 0.8, 0.3); // Similar pattern with noise
                
                DrawImageOnCanvas(currentImage1, Image1Canvas, Colors.Blue);
                DrawImageOnCanvas(currentImage2, Image2Canvas, Colors.Green);
                
                ResetCorrelationResults();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating pattern images: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CompareImages_Click(object sender, RoutedEventArgs e)
        {
            if (currentImage1 == null || currentImage2 == null)
            {
                string message = UseFileImagesRadio.IsChecked == true 
                    ? "Please select both images first!" 
                    : "Please generate images first!";
                MessageBox.Show(message, "No Images", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Ensure images are the same size for correlation analysis
                var (resizedImage1, resizedImage2) = ResizeImagesToSameSize(currentImage1, currentImage2);
                
                var pixels1 = ImageToPixelArray(resizedImage1);
                var pixels2 = ImageToPixelArray(resizedImage2);

                double correlation = PearsonCorrelation.Calculate(pixels1, pixels2);
                string interpretation = PearsonCorrelation.InterpretCorrelation(correlation);

                // Display results
                ImageCorrelationResult.Text = $"Pixel Intensity Correlation: {correlation:F4}";
                
                string sourceInfo = UseFileImagesRadio.IsChecked == true 
                    ? $"Analyzing correlation between:\n• {System.IO.Path.GetFileName(image1FilePath)}\n• {System.IO.Path.GetFileName(image2FilePath)}\n\n"
                    : "Analyzing correlation between generated images.\n\n";
                
                ImageInterpretation.Text = sourceInfo +
                    $"Interpretation: {interpretation}\n\n" +
                    GetCorrelationExplanation(correlation);

                // Update statistics
                UpdateImageStatistics(pixels1, pixels2, correlation);
                
                // Update correlation strength indicator
                UpdateCorrelationStrengthIndicator(correlation);
                
                // Update chart
                UpdateImageChart(pixels1, pixels2);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error analyzing images: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}", "Analysis Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private (double[,], double[,]) ResizeImagesToSameSize(double[,] image1, double[,] image2)
        {
            int width1 = image1.GetLength(0), height1 = image1.GetLength(1);
            int width2 = image2.GetLength(0), height2 = image2.GetLength(1);
            
            // If images are already the same size, return as-is
            if (width1 == width2 && height1 == height2)
                return (image1, image2);
            
            // Use the smaller dimensions to avoid upscaling
            int targetWidth = Math.Min(width1, width2);
            int targetHeight = Math.Min(height1, height2);
            
            var resized1 = ResizeImage(image1, targetWidth, targetHeight);
            var resized2 = ResizeImage(image2, targetWidth, targetHeight);
            
            return (resized1, resized2);
        }

        private double[,] ResizeImage(double[,] image, int newWidth, int newHeight)
        {
            int oldWidth = image.GetLength(0);
            int oldHeight = image.GetLength(1);
            
            if (oldWidth == newWidth && oldHeight == newHeight)
                return image;
            
            var resized = new double[newWidth, newHeight];
            
            for (int x = 0; x < newWidth; x++)
            {
                for (int y = 0; y < newHeight; y++)
                {
                    // Simple nearest neighbor resampling
                    int sourceX = (int)((double)x * oldWidth / newWidth);
                    int sourceY = (int)((double)y * oldHeight / newHeight);
                    
                    sourceX = Math.Min(sourceX, oldWidth - 1);
                    sourceY = Math.Min(sourceY, oldHeight - 1);
                    
                    resized[x, y] = image[sourceX, sourceY];
                }
            }
            
            return resized;
        }

        private string GetCorrelationExplanation(double correlation)
        {
            double absCorr = Math.Abs(correlation);
            
            if (absCorr >= 0.9)
                return "The images show very similar pixel intensity patterns. This indicates high structural similarity.";
            else if (absCorr >= 0.7)
                return "The images show strong similarity in pixel intensity patterns. Significant structural correlation exists.";
            else if (absCorr >= 0.5)
                return "The images show moderate similarity in pixel intensity patterns. Some structural correlation exists.";
            else if (absCorr >= 0.3)
                return "The images show weak similarity in pixel intensity patterns. Limited structural correlation.";
            else if (absCorr >= 0.1)
                return "The images show very weak similarity in pixel intensity patterns. Minimal structural correlation.";
            else
                return "The images show no significant correlation in pixel intensity patterns. They are structurally different.";
        }

        private void UpdateImageStatistics(double[] pixels1, double[] pixels2, double correlation)
        {
            try
            {
                var mean1 = pixels1.Average();
                var mean2 = pixels2.Average();
                var std1 = Math.Sqrt(pixels1.Select(p => Math.Pow(p - mean1, 2)).Average());
                var std2 = Math.Sqrt(pixels2.Select(p => Math.Pow(p - mean2, 2)).Average());
                
                ImageStatistics.Text = $"Image Statistics:\n" +
                    $"• Image 1: Mean intensity = {mean1:F3}, Std Dev = {std1:F3}\n" +
                    $"• Image 2: Mean intensity = {mean2:F3}, Std Dev = {std2:F3}\n" +
                    $"• Pixel count: {pixels1.Length:N0} pixels each\n" +
                    $"• R² (explained variance): {Math.Pow(correlation, 2):F4}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating image statistics: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateCorrelationStrengthIndicator(double correlation)
        {
            try
            {
                CorrelationStrengthBar.Value = correlation;
                CorrelationStrengthText.Text = $"{correlation:F3}";
                
                // Color the progress bar based on correlation strength
                var color = Math.Abs(correlation) switch
                {
                    >= 0.7 => "#FF28A745", // Green for strong
                    >= 0.5 => "#FFFFC107", // Yellow for moderate
                    >= 0.3 => "#FFFD7E14", // Orange for weak
                    _ => "#FFDC3545"       // Red for very weak/none
                };
                
                CorrelationStrengthBar.Foreground = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating correlation strength indicator: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetCorrelationResults()
        {
            try
            {
                if (ImageCorrelationResult != null) ImageCorrelationResult.Text = "No analysis performed yet";
                if (ImageInterpretation != null) ImageInterpretation.Text = "";
                if (ImageStatistics != null) ImageStatistics.Text = "";
                if (CorrelationStrengthBar != null) CorrelationStrengthBar.Value = 0;
                if (CorrelationStrengthText != null) CorrelationStrengthText.Text = "No correlation calculated";
                if (CorrelationStrengthBar != null) CorrelationStrengthBar.Foreground = new SolidColorBrush(Colors.LightGray);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error resetting correlation results: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearImagePreviews()
        {
            try
            {
                if (Image1Canvas != null) Image1Canvas.Children.Clear();
                if (Image2Canvas != null) Image2Canvas.Children.Clear();
                if (Image1PathTextBox != null) Image1PathTextBox.Text = "No image selected";
                if (Image2PathTextBox != null) Image2PathTextBox.Text = "No image selected";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error clearing image previews: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private double[,] GenerateRandomImage(int width, int height)
        {
            var image = new double[width, height];
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    image[i, j] = random.NextDouble();
                }
            }
            return image;
        }

        private double[,] GeneratePatternImage(int width, int height, PatternType pattern, double baseValue = 1.0, double noiseLevel = 0.1)
        {
            var image = new double[width, height];
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    double value = pattern switch
                    {
                        PatternType.Diagonal => (i + j) % 2 == 0 ? baseValue : 0.2,
                        PatternType.Concentric => Math.Sin(Math.Sqrt((i - width/2.0) * (i - width/2.0) + (j - height/2.0) * (j - height/2.0)) * 0.3) * baseValue,
                        _ => baseValue
                    };
                    
                    // Add noise
                    value += (random.NextDouble() - 0.5) * noiseLevel;
                    image[i, j] = Math.Max(0, Math.Min(1, value));
                }
            }
            return image;
        }

        private void DrawImageOnCanvas(double[,] image, Canvas canvas, System.Windows.Media.Color color)
        {
            try
            {
                canvas.Children.Clear();
                int width = image.GetLength(0);
                int height = image.GetLength(1);
                double cellWidth = canvas.Width / width;
                double cellHeight = canvas.Height / height;

                for (int i = 0; i < width; i++)
                {
                    for (int j = 0; j < height; j++)
                    {
                        var rect = new System.Windows.Shapes.Rectangle
                        {
                            Width = cellWidth,
                            Height = cellHeight,
                            Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(
                                (byte)(image[i, j] * 255),
                                color.R, color.G, color.B))
                        };
                        
                        Canvas.SetLeft(rect, i * cellWidth);
                        Canvas.SetTop(rect, j * cellHeight);
                        canvas.Children.Add(rect);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error drawing image on canvas: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Overload for backward compatibility
        private void DrawImageOnCanvas(double[,] image, System.Windows.Media.Color color)
        {
            // This method is kept for any existing calls, but we'll primarily use the new one
            DrawImageOnCanvas(image, Image1Canvas, color);
        }

        private double[] ImageToPixelArray(double[,] image)
        {
            int width = image.GetLength(0);
            int height = image.GetLength(1);
            var pixels = new double[width * height];
            
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    pixels[i * height + j] = image[i, j];
                }
            }
            return pixels;
        }

        private void UpdateImageChart(double[] pixels1, double[] pixels2)
        {
            try
            {
                ImageChart.Children.Clear();
                
                if (pixels1.Length == 0 || pixels2.Length == 0) return;
                
                double chartWidth = ImageChart.ActualWidth > 0 ? ImageChart.ActualWidth : 300;
                double chartHeight = ImageChart.ActualHeight > 0 ? ImageChart.ActualHeight : 200;
                
                // Chart margins
                double marginLeft = 40, marginRight = 20, marginTop = 20, marginBottom = 40;
                double plotWidth = chartWidth - marginLeft - marginRight;
                double plotHeight = chartHeight - marginTop - marginBottom;
                
                // Find data ranges
                double minX = pixels1.Min(), maxX = pixels1.Max();
                double minY = pixels2.Min(), maxY = pixels2.Max();
                
                // Add some padding to the ranges
                double rangeX = maxX - minX;
                double rangeY = maxY - minY;
                if (rangeX == 0) rangeX = 1;
                if (rangeY == 0) rangeY = 1;
                
                minX -= rangeX * 0.05;
                maxX += rangeX * 0.05;
                minY -= rangeY * 0.05;
                maxY += rangeY * 0.05;
                
                // Draw axes
                DrawChartAxes(ImageChart, marginLeft, marginTop, plotWidth, plotHeight, minX, maxX, minY, maxY, "Image 1 Pixel Intensity", "Image 2 Pixel Intensity");
                
                // Plot scatter points
                for (int i = 0; i < Math.Min(pixels1.Length, 1000); i++) // Limit points for performance
                {
                    double x = marginLeft + (pixels1[i] - minX) / (maxX - minX) * plotWidth;
                    double y = marginTop + plotHeight - (pixels2[i] - minY) / (maxY - minY) * plotHeight;
                    
                    var dot = new Ellipse
                    {
                        Width = 2,
                        Height = 2,
                        Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(180, 65, 105, 225))
                    };
                    
                    Canvas.SetLeft(dot, x - 1);
                    Canvas.SetTop(dot, y - 1);
                    ImageChart.Children.Add(dot);
                }
                
                // Draw correlation line if there's a strong relationship
                double correlation = PearsonCorrelation.Calculate(pixels1, pixels2);
                if (Math.Abs(correlation) > 0.3)
                {
                    DrawCorrelationLine(ImageChart, marginLeft, marginTop, plotWidth, plotHeight, minX, maxX, minY, maxY, pixels1, pixels2);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating image chart: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Molecular Imaging

        private void SimulateMolecular_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double concA = ConcentrationA.Value;
                double concB = ConcentrationB.Value;
                double noiseA = NoiseA.Value;
                double noiseB = NoiseB.Value;

                var timePoints = Enumerable.Range(0, 100).Select(i => i * 0.1).ToArray();
                var signalA = GenerateMolecularSignal(timePoints, concA, noiseA, 0.5, 1.2);
                var signalB = GenerateMolecularSignal(timePoints, concB, noiseB, 0.7, 1.0);

                double correlation = PearsonCorrelation.Calculate(signalA, signalB);
                string interpretation = PearsonCorrelation.InterpretCorrelation(correlation);

                MolecularCorrelationResult.Text = $"Molecular Signal Correlation: {correlation:F4}";
                MolecularInterpretation.Text = $"Interpretation: {interpretation}\n\n" +
                    $"This simulates molecular interaction analysis used in drug discovery, " +
                    $"protein binding studies, and cellular imaging. High correlation might " +
                    $"indicate co-localization or interaction between molecules.";

                UpdateMolecularChart(timePoints, signalA, signalB);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error simulating molecular interaction: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private double[] GenerateMolecularSignal(double[] timePoints, double concentration, double noiseLevel, double decayRate, double phase)
        {
            return timePoints.Select(t => 
                concentration * Math.Exp(-decayRate * t) * Math.Sin(phase * t) + 
                (random.NextDouble() - 0.5) * noiseLevel
            ).ToArray();
        }

        private void UpdateMolecularChart(double[] timePoints, double[] signalA, double[] signalB)
        {
            try
            {
                MolecularChart.Children.Clear();
                
                if (timePoints.Length == 0) return;
                
                double chartWidth = MolecularChart.ActualWidth > 0 ? MolecularChart.ActualWidth : 400;
                double chartHeight = MolecularChart.ActualHeight > 0 ? MolecularChart.ActualHeight : 250;
                
                // Chart margins
                double marginLeft = 50, marginRight = 20, marginTop = 20, marginBottom = 40;
                double plotWidth = chartWidth - marginLeft - marginRight;
                double plotHeight = chartHeight - marginTop - marginBottom;
                
                // Find data ranges
                double minTime = timePoints.Min(), maxTime = timePoints.Max();
                double minSignal = Math.Min(signalA.Min(), signalB.Min());
                double maxSignal = Math.Max(signalA.Max(), signalB.Max());
                
                // Add padding
                double timeRange = maxTime - minTime;
                double signalRange = maxSignal - minSignal;
                if (signalRange == 0) signalRange = 1;
                
                minSignal -= signalRange * 0.1;
                maxSignal += signalRange * 0.1;
                
                // Draw axes
                DrawChartAxes(MolecularChart, marginLeft, marginTop, plotWidth, plotHeight, minTime, maxTime, minSignal, maxSignal, "Time (seconds)", "Signal Intensity");
                
                // Draw signal A
                DrawLineSeries(MolecularChart, timePoints, signalA, marginLeft, marginTop, plotWidth, plotHeight, minTime, maxTime, minSignal, maxSignal, Colors.Red, "Molecule A", 2);
                
                // Draw signal B
                DrawLineSeries(MolecularChart, timePoints, signalB, marginLeft, marginTop, plotWidth, plotHeight, minTime, maxTime, minSignal, maxSignal, Colors.Blue, "Molecule B", 2);
                
                // Add legend
                DrawLegend(MolecularChart, new[] { ("Molecule A", Colors.Red), ("Molecule B", Colors.Blue) }, plotWidth + marginLeft - 100, marginTop + 10);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating molecular chart: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Data Analysis

        private void DatasetComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (DatasetComboBox.SelectedItem is ComboBoxItem item)
                {
                    bool isCustom = item.Tag?.ToString() == "custom";
                    CustomDataGroup.IsEnabled = isCustom;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in dataset selection: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AnalyzeData_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var (dataX, dataY, description) = GetSelectedDataset();
                
                if (dataX == null || dataY == null)
                {
                    MessageBox.Show("Please select a valid dataset or enter custom data.", "Invalid Data", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                double correlation = PearsonCorrelation.Calculate(dataX, dataY);
                string interpretation = PearsonCorrelation.InterpretCorrelation(correlation);

                DataCorrelationResult.Text = $"Correlation Coefficient: {correlation:F4}";
                DataInterpretation.Text = $"Interpretation: {interpretation}\n\nDataset: {description}";

                UpdateStatisticalSummary(dataX, dataY, correlation);
                UpdateDataChart(dataX, dataY);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error analyzing data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private (double[]? dataX, double[]? dataY, string description) GetSelectedDataset()
        {
            if (DatasetComboBox.SelectedItem is not ComboBoxItem item) 
                return (null, null, "");

            return item.Tag?.ToString() switch
            {
                "temp_pressure" => (
                    new double[] { 20, 25, 30, 35, 40, 45, 50, 55, 60, 65 },
                    new double[] { 1013, 1020, 1028, 1035, 1043, 1050, 1058, 1065, 1073, 1080 },
                    "Temperature vs Atmospheric Pressure - shows strong positive correlation"
                ),
                "drug_response" => (
                    new double[] { 0.1, 0.5, 1.0, 2.0, 5.0, 10.0, 20.0, 50.0, 100.0, 200.0 },
                    new double[] { 5, 15, 28, 45, 68, 82, 91, 96, 98, 99 },
                    "Drug Dose vs Response Rate - shows strong positive correlation with saturation"
                ),
                "custom" => ParseCustomData(),
                _ => (null, null, "")
            };
        }

        private (double[]? dataX, double[]? dataY, string description) ParseCustomData()
        {
            try
            {
                var dataX = CustomDataX.Text.Split(',').Select(s => double.Parse(s.Trim())).ToArray();
                var dataY = CustomDataY.Text.Split(',').Select(s => double.Parse(s.Trim())).ToArray();
                
                if (dataX.Length != dataY.Length)
                    throw new ArgumentException("X and Y datasets must have the same length");
                    
                return (dataX, dataY, "Custom dataset");
            }
            catch
            {
                return (null, null, "");
            }
        }

        private void UpdateStatisticalSummary(double[] dataX, double[] dataY, double correlation)
        {
            try
            {
                var meanX = dataX.Average();
                var meanY = dataY.Average();
                var stdX = Math.Sqrt(dataX.Select(x => Math.Pow(x - meanX, 2)).Average());
                var stdY = Math.Sqrt(dataY.Select(y => Math.Pow(y - meanY, 2)).Average());

                StatisticalSummary.Text = $"Sample Size: {dataX.Length}\n" +
                    $"X: Mean = {meanX:F2}, Std = {stdX:F2}\n" +
                    $"Y: Mean = {meanY:F2}, Std = {stdY:F2}\n" +
                    $"Correlation: {correlation:F4}\n" +
                    $"R²: {Math.Pow(correlation, 2):F4}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating statistical summary: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateDataChart(double[] dataX, double[] dataY)
        {
            try
            {
                DataChart.Children.Clear();
                
                if (dataX.Length == 0 || dataY.Length == 0) return;
                
                double chartWidth = DataChart.ActualWidth > 0 ? DataChart.ActualWidth : 400;
                double chartHeight = DataChart.ActualHeight > 0 ? DataChart.ActualHeight : 350;
                
                // Chart margins
                double marginLeft = 60, marginRight = 20, marginTop = 20, marginBottom = 50;
                double plotWidth = chartWidth - marginLeft - marginRight;
                double plotHeight = chartHeight - marginTop - marginBottom;
                
                // Find data ranges
                double minX = dataX.Min(), maxX = dataX.Max();
                double minY = dataY.Min(), maxY = dataY.Max();
                
                // Add padding
                double rangeX = maxX - minX;
                double rangeY = maxY - minY;
                if (rangeX == 0) rangeX = 1;
                if (rangeY == 0) rangeY = 1;
                
                minX -= rangeX * 0.1;
                maxX += rangeX * 0.1;
                minY -= rangeY * 0.1;
                maxY += rangeY * 0.1;
                
                // Draw axes
                DrawChartAxes(DataChart, marginLeft, marginTop, plotWidth, plotHeight, minX, maxX, minY, maxY, "X Variable", "Y Variable");
                
                // Plot data points
                for (int i = 0; i < dataX.Length; i++)
                {
                    double x = marginLeft + (dataX[i] - minX) / (maxX - minX) * plotWidth;
                    double y = marginTop + plotHeight - (dataY[i] - minY) / (maxY - minY) * plotHeight;
                    
                    var dot = new Ellipse
                    {
                        Width = 8,
                        Height = 8,
                        Fill = new SolidColorBrush(Colors.Blue),
                        Stroke = new SolidColorBrush(Colors.DarkBlue),
                        StrokeThickness = 1
                    };
                    
                    Canvas.SetLeft(dot, x - 4);
                    Canvas.SetTop(dot, y - 4);
                    DataChart.Children.Add(dot);
                }
                
                // Draw correlation line
                DrawCorrelationLine(DataChart, marginLeft, marginTop, plotWidth, plotHeight, minX, maxX, minY, maxY, dataX, dataY);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating data chart: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #region Chart Helper Methods

        private void DrawChartAxes(Canvas canvas, double marginLeft, double marginTop, double plotWidth, double plotHeight, 
            double minX, double maxX, double minY, double maxY, string xLabel, string yLabel)
        {
            // Draw X axis
            var xAxis = new Line
            {
                X1 = marginLeft,
                Y1 = marginTop + plotHeight,
                X2 = marginLeft + plotWidth,
                Y2 = marginTop + plotHeight,
                Stroke = new SolidColorBrush(Colors.Black),
                StrokeThickness = 1
            };
            canvas.Children.Add(xAxis);
            
            // Draw Y axis
            var yAxis = new Line
            {
                X1 = marginLeft,
                Y1 = marginTop,
                X2 = marginLeft,
                Y2 = marginTop + plotHeight,
                Stroke = new SolidColorBrush(Colors.Black),
                StrokeThickness = 1
            };
            canvas.Children.Add(yAxis);
            
            // Add axis labels
            var xLabelText = new TextBlock
            {
                Text = xLabel,
                FontSize = 10,
                Foreground = new SolidColorBrush(Colors.Black)
            };
            Canvas.SetLeft(xLabelText, marginLeft + plotWidth / 2 - 40);
            Canvas.SetTop(xLabelText, marginTop + plotHeight + 25);
            canvas.Children.Add(xLabelText);
            
            var yLabelText = new TextBlock
            {
                Text = yLabel,
                FontSize = 10,
                Foreground = new SolidColorBrush(Colors.Black)
            };
            Canvas.SetLeft(yLabelText, 5);
            Canvas.SetTop(yLabelText, marginTop + plotHeight / 2 - 10);
            canvas.Children.Add(yLabelText);
            
            // Add tick marks and values
            DrawAxisTicks(canvas, marginLeft, marginTop, plotWidth, plotHeight, minX, maxX, minY, maxY);
        }

        private void DrawAxisTicks(Canvas canvas, double marginLeft, double marginTop, double plotWidth, double plotHeight,
            double minX, double maxX, double minY, double maxY)
        {
            // X axis ticks
            for (int i = 0; i <= 5; i++)
            {
                double value = minX + (maxX - minX) * i / 5;
                double x = marginLeft + plotWidth * i / 5;
                
                var tick = new Line
                {
                    X1 = x,
                    Y1 = marginTop + plotHeight,
                    X2 = x,
                    Y2 = marginTop + plotHeight + 5,
                    Stroke = new SolidColorBrush(Colors.Black),
                    StrokeThickness = 1
                };
                canvas.Children.Add(tick);
                
                var label = new TextBlock
                {
                    Text = value.ToString("F1"),
                    FontSize = 8,
                    Foreground = new SolidColorBrush(Colors.Black)
                };
                Canvas.SetLeft(label, x - 10);
                Canvas.SetTop(label, marginTop + plotHeight + 8);
                canvas.Children.Add(label);
            }
            
            // Y axis ticks
            for (int i = 0; i <= 5; i++)
            {
                double value = minY + (maxY - minY) * i / 5;
                double y = marginTop + plotHeight - plotHeight * i / 5;
                
                var tick = new Line
                {
                    X1 = marginLeft - 5,
                    Y1 = y,
                    X2 = marginLeft,
                    Y2 = y,
                    Stroke = new SolidColorBrush(Colors.Black),
                    StrokeThickness = 1
                };
                canvas.Children.Add(tick);
                
                var label = new TextBlock
                {
                    Text = value.ToString("F1"),
                    FontSize = 8,
                    Foreground = new SolidColorBrush(Colors.Black)
                };
                Canvas.SetLeft(label, marginLeft - 35);
                Canvas.SetTop(label, y - 6);
                canvas.Children.Add(label);
            }
        }

        private void DrawLineSeries(Canvas canvas, double[] xData, double[] yData, double marginLeft, double marginTop,
            double plotWidth, double plotHeight, double minX, double maxX, double minY, double maxY, 
            System.Windows.Media.Color color, string name, double thickness)
        {
            for (int i = 0; i < xData.Length - 1; i++)
            {
                double x1 = marginLeft + (xData[i] - minX) / (maxX - minX) * plotWidth;
                double y1 = marginTop + plotHeight - (yData[i] - minY) / (maxY - minY) * plotHeight;
                double x2 = marginLeft + (xData[i + 1] - minX) / (maxX - minX) * plotWidth;
                double y2 = marginTop + plotHeight - (yData[i + 1] - minY) / (maxY - minY) * plotHeight;
                
                var line = new Line
                {
                    X1 = x1,
                    Y1 = y1,
                    X2 = x2,
                    Y2 = y2,
                    Stroke = new SolidColorBrush(color),
                    StrokeThickness = thickness
                };
                canvas.Children.Add(line);
            }
        }

        private void DrawCorrelationLine(Canvas canvas, double marginLeft, double marginTop, double plotWidth, double plotHeight,
            double minX, double maxX, double minY, double maxY, double[] dataX, double[] dataY)
        {
            // Calculate linear regression line
            double n = dataX.Length;
            double sumX = dataX.Sum();
            double sumY = dataY.Sum();
            double sumXY = dataX.Zip(dataY, (x, y) => x * y).Sum();
            double sumX2 = dataX.Select(x => x * x).Sum();
            
            double slope = (n * sumXY - sumX * sumY) / (n * sumX2 - sumX * sumX);
            double intercept = (sumY - slope * sumX) / n;
            
            // Draw the line
            double x1 = marginLeft;
            double y1 = marginTop + plotHeight - (slope * minX + intercept - minY) / (maxY - minY) * plotHeight;
            double x2 = marginLeft + plotWidth;
            double y2 = marginTop + plotHeight - (slope * maxX + intercept - minY) / (maxY - minY) * plotHeight;
            
            var line = new Line
            {
                X1 = x1,
                Y1 = y1,
                X2 = x2,
                Y2 = y2,
                Stroke = new SolidColorBrush(Colors.Red),
                StrokeThickness = 2,
                StrokeDashArray = new DoubleCollection { 5, 3 }
            };
            canvas.Children.Add(line);
        }

        private void DrawLegend(Canvas canvas, (string name, System.Windows.Media.Color color)[] items, double x, double y)
        {
            for (int i = 0; i < items.Length; i++)
            {
                var line = new Line
                {
                    X1 = x,
                    Y1 = y + i * 20 + 8,
                    X2 = x + 20,
                    Y2 = y + i * 20 + 8,
                    Stroke = new SolidColorBrush(items[i].color),
                    StrokeThickness = 3
                };
                canvas.Children.Add(line);
                
                var label = new TextBlock
                {
                    Text = items[i].name,
                    FontSize = 10,
                    Foreground = new SolidColorBrush(Colors.Black)
                };
                Canvas.SetLeft(label, x + 25);
                Canvas.SetTop(label, y + i * 20);
                canvas.Children.Add(label);
            }
        }

        #endregion

        #endregion
    }

    public enum PatternType
    {
        Diagonal,
        Concentric
    }
}