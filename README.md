[Extension available in Visual Studio Marketplace](https://visualstudiogallery.msdn.microsoft.com/d2055300-5075-4059-a305-56422f4e29b5)

[![Build Status](https://dev.azure.com/balakin/VSOutputEnhancer/_apis/build/status/nbalakin.VSOutputEnhancer?branchName=master)](https://dev.azure.com/balakin/VSOutputEnhancer/_build/latest?definitionId=24?branchName=master)

# VSOutputEnhancer
Output enhancer is extension that add styling to Visual Studio output window.

For now it supports coloring of build/build order output:  
* Build/rebuild result message
* Publish result messages
* Compiler errors and warnings
* npm and bower errors and warnings

Debug output:
* Trace error and warning messages
* The first standalone uppercase keyword determines the highlight color for the entire line.
* "Exception thown" message

### Debug output settings

Open **Tools → Options → Output Enhancer → Debug Output** to customize highlighting.

| Setting | Default |
| --- | --- |
| Match warnings and errors anywhere in a line | True |
| Warning keywords | `WARN, WARNING` |
| Error keywords | `ERROR` |
| Warning color | Light `#D0A825`, dark `#E9D585` |
| Error color | Light `#BF0606`, dark `#D85050` |

Enter comma-separated keywords, for example `ERROR, FATAL`. Entries are saved in uppercase and matched literally. Clear a list to disable its keyword matches. Set matching anywhere to **False** to accept keywords only at the start of a line or after an initial `D3D12 ` prefix.

The color swatches preview the active colors. **Theme default** follows your Visual Studio theme. Pick a custom color or enter a hex value such as `#FF7700`. To restore the default, clear the field or enter `Theme default`. Standard .NET trace warnings and errors share these colors and remain enabled independently of the keyword lists.

![Build output screenshot](https://cloud.githubusercontent.com/assets/3763386/11503856/4ab01b88-984b-11e5-8921-1ca7135235af.png)

![Debug output screenshot](https://cloud.githubusercontent.com/assets/3763386/11503855/4aa71c54-984b-11e5-8fba-43412aba6348.png)

--

Icon based on [Yosemite Sublime Text Icon](https://dribbble.com/shots/1827862-Yosemite-Sublime-Text-Icon) by [Jannik Siebert](https://dribbble.com/janniks).
