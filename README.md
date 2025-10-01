# Secret Message Decoder

A C# console application that decodes secret messages from Google Docs by parsing coordinate data and reconstructing the message in a grid format.

## Overview

This application fetches HTML content from a Google Docs URL, parses coordinate data (x, y, character), and reconstructs the secret message by placing characters in their correct grid positions.

## Features

- **Web Scraping**: Fetches content directly from Google Docs URLs
- **HTML Parsing**: Uses HtmlAgilityPack to parse table data
- **Coordinate Processing**: Handles x, y coordinates and character mapping
- **Grid Reconstruction**: Builds and displays the secret message in a readable grid format
- **Error Handling**: Robust error handling for network and parsing issues

## Requirements

- .NET 8.0 or later
- HtmlAgilityPack NuGet package

## Installation

1. Clone this repository:
   ```bash
   git clone https://github.com/mengxie/DecodingSecretMessage.git
   cd DecodingSecretMessage
   ```

2. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

3. Build the project:
   ```bash
   dotnet build
   ```

## Usage

1. Run the application:
   ```bash
   dotnet run
   ```

2. The application will automatically process the configured Google Docs URL and display the decoded secret message.

## Configuration

To decode a different secret message, modify the `testUrl` variable in `Program.cs`:

```csharp
string testUrl = "https://docs.google.com/document/d/your-document-id/pub";
```

## How It Works

1. **Data Fetching**: The application loads HTML content from the specified Google Docs URL
2. **Table Parsing**: It identifies and parses table rows containing coordinate data
3. **Header Detection**: Automatically detects column headers (x-coordinate, character, y-coordinate)
4. **Data Extraction**: Extracts and validates coordinate and character data
5. **Grid Construction**: Builds a 2D grid using the minimum and maximum coordinates
6. **Message Display**: Outputs the reconstructed secret message

## Project Structure

```
DecodingSecretMessage/
├── Program.cs              # Main application logic
├── DecodingSecretMessage.csproj  # Project file
├── .gitignore             # Git ignore file
└── README.md              # This file
```

## Dependencies

- **HtmlAgilityPack**: For HTML parsing and web scraping
- **System.Net.Http**: For HTTP requests
- **System.Threading.Tasks**: For asynchronous operations

## Example Output

The application will display the decoded secret message in a grid format, with each character positioned according to its x, y coordinates.

## Error Handling

The application includes comprehensive error handling for:
- Network connectivity issues
- Invalid URLs
- Malformed HTML content
- Missing or invalid coordinate data

## License

This project is open source and available under the MIT License.

## Contributing

Feel free to submit issues, feature requests, or pull requests to improve this project.

## Author

Created by mengxie
