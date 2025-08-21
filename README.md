# 📊 Pearson Correlation Algorithm - Real World Applications

[![.NET](https://img.shields.io/badge/.NET-8.0-blue)](https://dotnet.microsoft.com/download)
[![WPF](https://img.shields.io/badge/WPF-Windows%20Presentation%20Foundation-lightblue)](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Windows-yellow)](https://www.microsoft.com/windows)

A comprehensive Windows Presentation Foundation (WPF) application that demonstrates real-world applications of the Pearson Correlation Algorithm across three major domains: **Image Processing**, **Molecular Imaging**, and **Data Analysis**.

![Application Screenshot](docs/app-preview.png)

## 🌟 Overview

This application showcases how Pearson correlation analysis can be applied to solve complex problems in various scientific and analytical domains. It provides an intuitive interface for users to understand correlation relationships through interactive visualizations and real-time analysis.

### 🎯 Key Features

- **📸 Image Processing**: Analyze pixel intensity correlations between images
- **🧬 Molecular Imaging**: Simulate molecular interaction signals and correlations
- **📈 Data Analysis**: Perform correlation analysis on various datasets
- **📊 Interactive Charts**: Real-time visualization with custom Canvas-based charts
- **🔍 Statistical Insights**: Comprehensive statistical summaries and interpretations
- **🎨 Professional UI**: Modern, user-friendly interface with color-coded correlation strength indicators

## 🏗️ Architecture & Technology Stack

### **Technology Stack**
- **Framework**: .NET 8.0 (Windows)
- **UI Technology**: Windows Presentation Foundation (WPF)
- **Language**: C# 12.0
- **Image Processing**: System.Drawing.Common
- **Dependencies**: LiveChartsCore.SkiaSharpView.WPF, SkiaSharp

### **Project Structure**
```
CorrelationAlgorithm/
├── 📁 Properties/
├── 📄 Program.cs              # Application entry point
├── 📄 App.xaml               # Application resources and styles
├── 📄 App.xaml.cs            # Application code-behind
├── 📄 MainWindow.xaml        # Main window UI definition
├── 📄 MainWindow.xaml.cs     # Main application logic
├── 📄 CorrelationAlgorithm.csproj  # Project configuration
└── 📄 .gitignore            # Git ignore rules
```

## 🚀 Getting Started

### **Prerequisites**
- Windows 10/11
- .NET 8.0 SDK or later
- Visual Studio 2022 or later (recommended)

### **Installation**

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/correlation-algorithm.git
   cd correlation-algorithm
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the application**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

### **Alternative: Visual Studio**
1. Open `CorrelationAlgorithm.sln` in Visual Studio
2. Press `F5` to build and run

## 🎮 How to Use

### **1. 📸 Image Processing Tab**

**Analyze pixel intensity correlations between images:**

- **Load Images**: Choose between loading external image files or generating synthetic images
- **File Mode**: Select two images (JPG, PNG, BMP, TIFF formats supported)
- **Generation Mode**: Create noise patterns or structured patterns for testing
- **Analysis**: Click "Analyze Pixel Correlation" to compute correlation coefficients
- **Results**: View correlation strength indicator, statistical summary, and scatter plot

**Example Use Cases:**
- Medical image comparison
- Quality control in manufacturing
- Computer vision preprocessing
- Pattern recognition validation

### **2. 🧬 Molecular Imaging Tab**

**Simulate molecular interactions and signal correlations:**

- **Molecule Properties**: Adjust concentration (0.1-10 μM) and noise levels (0-1)
- **Real-time Simulation**: Modify parameters using interactive sliders
- **Signal Generation**: Generate time-series data with decay and phase parameters
- **Correlation Analysis**: Automatic correlation calculation between molecular signals
- **Applications**: Drug discovery, protein binding studies, cellular imaging

### **3. 📈 Data Analysis Tab**

**Perform correlation analysis on various datasets:**

- **Pre-built Datasets**:
  - Temperature vs Atmospheric Pressure
  - Drug Dose vs Response Rate
- **Custom Data**: Input your own comma-separated X,Y datasets
- **Statistical Summary**: Sample size, means, standard deviations, R² values
- **Visualization**: Scatter plots with trend lines and correlation analysis

## 📊 Features Deep Dive

### **Correlation Analysis Engine**
- **Algorithm**: Pearson Product-Moment Correlation Coefficient
- **Range**: -1.0 (perfect negative) to +1.0 (perfect positive correlation)
- **Interpretation**: Automatic correlation strength categorization
- **Statistical Metrics**: Mean, standard deviation, R² (explained variance)

### **Visualization Capabilities**
- **Custom Canvas Charts**: High-performance, lightweight charting
- **Scatter Plots**: Real-time data point visualization
- **Line Series**: Time-series molecular signal display
- **Trend Lines**: Linear regression with correlation indicators
- **Color Coding**: Visual correlation strength representation

### **Image Processing Features**
- **Multi-format Support**: JPG, PNG, BMP, TIFF, TIF
- **Automatic Resizing**: Performance optimization for large images
- **Grayscale Conversion**: Standard luminance formula (0.299R + 0.587G + 0.114B)
- **Pattern Generation**: Diagonal and concentric test patterns
- **Real-time Preview**: Visual image representation on canvas

## 🧮 Mathematical Foundation

### **Pearson Correlation Formula**
```
r = Σ[(xi - x̄)(yi - ȳ)] / √[Σ(xi - x̄)² × Σ(yi - ȳ)²]
```

Where:
- `r` = Pearson correlation coefficient
- `xi, yi` = Individual data points
- `x̄, ȳ` = Sample means
- `Σ` = Summation operator

### **Correlation Interpretation Scale**
| Range | Interpretation | Color Code |
|-------|---------------|------------|
| 0.9 to 1.0 | Very Strong Positive | 🟢 Green |
| 0.7 to 0.9 | Strong Positive | 🟡 Yellow |
| 0.5 to 0.7 | Moderate Positive | 🟠 Orange |
| 0.3 to 0.5 | Weak Positive | 🔴 Red |
| -0.3 to 0.3 | No Correlation | ⚪ Gray |
| -0.5 to -0.3 | Weak Negative | 🔴 Red |
| -0.7 to -0.5 | Moderate Negative | 🟠 Orange |
| -0.9 to -0.7 | Strong Negative | 🟡 Yellow |
| -1.0 to -0.9 | Very Strong Negative | 🟢 Green |

## 🔧 Development

### **Building from Source**
```bash
# Clone the repository
git clone https://github.com/yourusername/correlation-algorithm.git

# Navigate to project directory
cd correlation-algorithm/CorrelationAlgorithm

# Restore NuGet packages
dotnet restore

# Build the project
dotnet build --configuration Release

# Run the application
dotnet run --configuration Release
```

### **Project Dependencies**
```xml
<PackageReference Include="System.Drawing.Common" Version="8.0.0" />
<PackageReference Include="LiveChartsCore.SkiaSharpView.WPF" Version="2.0.0-rc2" />
<PackageReference Include="SkiaSharp" Version="2.88.6" />
```

### **Code Structure**
- **MainWindow.xaml.cs**: Main application logic with three primary regions:
  - `Image Processing`: Image loading, pattern generation, pixel analysis
  - `Molecular Imaging`: Signal simulation, molecular interaction modeling
  - `Data Analysis`: Dataset management, statistical analysis
- **Chart Helper Methods**: Custom canvas-based charting implementation
- **Error Handling**: Comprehensive exception handling with user-friendly messages

## 🎨 UI/UX Design

### **Design Principles**
- **Tabbed Interface**: Organized by application domain
- **Responsive Layout**: Adaptive to different window sizes
- **Professional Styling**: Modern color scheme with consistent branding
- **Interactive Elements**: Real-time sliders, progress bars, and visual indicators
- **Accessibility**: Clear labeling and logical tab order

### **Visual Elements**
- **Header**: Professional branding with application title and description
- **Progress Indicators**: Color-coded correlation strength visualization
- **Charts**: Interactive scatter plots and line series
- **Status Panels**: Real-time feedback and statistical summaries

## 🔬 Applications & Use Cases

### **Academic Research**
- Statistical analysis education
- Data science demonstrations
- Algorithm visualization
- Correlation theory illustration

### **Scientific Applications**
- Medical image analysis
- Molecular biology research
- Signal processing
- Quality control analysis

### **Industry Use Cases**
- Manufacturing quality assessment
- Financial data correlation
- Market research analysis
- Process optimization

## 🤝 Contributing

We welcome contributions! Please follow these guidelines:

1. **Fork the repository**
2. **Create a feature branch**: `git checkout -b feature/amazing-feature`
3. **Commit changes**: `git commit -m 'Add amazing feature'`
4. **Push to branch**: `git push origin feature/amazing-feature`
5. **Open a Pull Request**

### **Development Guidelines**
- Follow C# coding conventions
- Add appropriate error handling
- Include XML documentation for public methods
- Test on multiple datasets before submitting
- Update README.md if adding new features

## 📋 Requirements

### **System Requirements**
- **OS**: Windows 10 (version 1809) or later / Windows 11
- **Runtime**: .NET 8.0 Runtime
- **Memory**: 512 MB RAM minimum, 1 GB recommended
- **Storage**: 100 MB available space
- **Display**: 1024x768 minimum resolution

### **Development Requirements**
- **SDK**: .NET 8.0 SDK or later
- **IDE**: Visual Studio 2022 (Community/Professional/Enterprise)
- **Optional**: Visual Studio Code with C# extension

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👥 Authors

- **Your Name** - *Initial work* - [YourGitHub](https://github.com/kishoreravikumar)

## 🙏 Acknowledgments

- **Pearson Correlation**: Karl Pearson for the correlation coefficient
- **WPF Team**: Microsoft for the Windows Presentation Foundation
- **LiveCharts**: For charting library inspiration
- **Scientific Community**: For real-world application examples

## 📞 Support

If you encounter any issues or have questions:

1. **Check the Issues**: [GitHub Issues](https://github.com/kishoreravikumar/correlation-algorithm/issues)
2. **Create New Issue**: Provide detailed description and steps to reproduce
3. **Documentation**: Refer to this README and inline code comments

## 🔄 Version History

- **v1.0.0** - Initial release
  - Image processing correlation analysis
  - Molecular imaging simulation
  - Data analysis with pre-built datasets
  - Custom canvas-based charting
  - Professional UI with error handling

---

**📊 Ready to explore correlations? Download and start analyzing your data today!**