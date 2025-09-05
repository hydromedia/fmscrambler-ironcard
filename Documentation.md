# FM Scrambler Ironcard - Technical Documentation

## Table of Contents

1. [Project Overview](#project-overview)
2. [Architecture](#architecture)
3. [User Interface Features](#user-interface-features)
4. [Backend Systems](#backend-systems)
5. [Data Models](#data-models)
6. [Utility Classes](#utility-classes)
7. [Data Files](#data-files)
8. [Build and Deployment](#build-and-deployment)

## Project Overview

FM Ironcard Randomizer is a Yu-Gi-Oh Forbidden Memories ROM randomization tool that modifies game data to create varied gameplay experiences. The application reads game disc images (ISO/BIN/CUE), randomizes various game elements, and outputs modified game files.

### Core Purpose
- Randomize card attributes, types, and stats
- Modify fusion combinations and results  
- Alter duelist decks and card drop rates
- Customize equipment relationships
- Generate spoiler files for reference

### Technical Stack
- .NET Framework 4.5.2 (FMLib, ScramblerUI) and 4.6.2 (FMScrambler_Proto)
- WPF for user interface
- JSON for data storage and configuration
- Custom binary file manipulation for ROM patching

## Architecture

The solution consists of four main projects:

### ScramblerUI (Main Application)
- **Purpose**: WPF-based user interface
- **Framework**: .NET Framework 4.5.2
- **Key Files**: MainWindow.xaml, MainViewModel.cs
- **Responsibility**: User interaction, settings management, randomization orchestration

### FMLib (Core Library)
- **Purpose**: Core randomization logic and data models
- **Framework**: .NET Framework 4.5.2  
- **Key Directories**: Models, Randomizer, Utility, Data
- **Responsibility**: Game data manipulation, randomization algorithms, file I/O

### FMScrambler_Proto (Console Utilities)
- **Purpose**: Command-line prototype and testing utilities
- **Framework**: .NET Framework 4.6.2
- **Responsibility**: Development testing and standalone operations

### FMTests (Test Project)
- **Purpose**: Unit testing framework
- **Framework**: .NET Framework
- **Responsibility**: Validation of randomization logic

## User Interface Features

The application features a tabbed interface with four main sections: Action, Randomizer, Settings, and Credits/Help.

### Action Tab

The Action tab handles file operations and execution:

#### File Options Group
- **Load SLUS/MRG Button**: Loads the game's core files (SLUS_014.11 and WA_MRG.MRG) from a directory. Automatically detects WA_MRG.MRG in the DATA folder if present.
- **Load Game (.cue/.bin) Button**: Loads game files from disc image formats (CUE/BIN, ISO, etc.). Alternative method to access game data.
- **Patch ISO Button**: Creates a patched version of the game disc image with randomized data applied. Only enabled after successful data loading.
- **Path Label**: Displays the currently loaded file path for user reference.

#### Seed Options Group  
- **Seed Text Box**: 9-character numeric seed for reproducible randomization. Seeds ensure identical results when using the same settings.
- **Generate Random Button**: Creates a new random seed automatically.

#### Action Group
- **Randomize! Button**: Executes the randomization process with current settings. Only enabled when game files are loaded and valid.

### Randomizer Tab

The main randomization configuration interface with extensive options:

#### Options Group (Left Panel)

**Card Attribute Randomization**
- **Randomize Attributes**: Assigns random attributes (1-14 range) to all cards
- **Randomize Types**: Assigns random types (1-24 range) to all cards  
- **Randomize Guardian Stars**: Assigns random guardian star pairs (1-24 range each)
- **Allow Glitch Guardian Stars**: Enables values that may cause visual glitches but provide unique gameplay

**Fusion System**
- **Randomize Fusions**: Pure random fusion result assignment
- **French Vanilla Fusions**: Intelligent fusion randomization that considers card similarity
- **Use FV Fusion Material Types**: When enabled, French Vanilla considers fusion material card types during replacement selection
- **French Vanilla Fusion Threshold (%)**: Attack similarity window (0-100%) for French Vanilla mode. Higher percentages allow more diverse replacements.

**Card Randomization Systems**
- **Randomize Card Drops**: Modifies duelist drop tables with configurable rate ranges (mutually exclusive with French Vanilla Drops)
- **French Vanilla Drops**: Applies intelligent selection to card drops instead of pure randomization (mutually exclusive with Randomize Card Drops)
- **Randomize Duelist Decks**: Randomizes the 2048 cards in each duelist's deck (mutually exclusive with French Vanilla Duelist Decks)
- **French Vanilla Duelist Decks**: Applies intelligent selection to deck composition (mutually exclusive with Randomize Duelist Decks)

**Card Statistics**
- **ATK/DEF Complete Randomization**: Enables attack/defense value randomization with configurable ranges
- **Stats by Totals**: Alternative stat system that preserves total ATK+DEF while redistributing values
  - **Variance (%)**: Percentage variation applied to total stats (±variance)
  - **Max Multiplier**: Maximum multiplier cap for individual stats (prevents extreme values). Now supports decimals (e.g., 1.5) for finer control.

**Equipment and Costs**
- **Randomize Equips**: Modifies card equipment relationships randomly
- **"000" Glitch Fusions**: Allows fusion results with IDs over 722 (may cause glitches)
- **Randomize Starchip Costs**: Randomizes card purchase costs with configurable ranges

**Drop Rate Configuration**
- **Min/Max Drop Rate**: Controls the range of drop rates (1-2048) when card drops are randomized
- Total drop rates per duelist sum to 2048 across three categories (BcdPow, SaPow, SaTec)

#### ATK/DEF Options Group (Right Panel)
- **Min/Max ATK**: Attack value ranges (0-5500) for complete randomization mode  
- **Min/Max DEF**: Defense value ranges (0-5500) for complete randomization mode
- Only enabled when "ATK/DEF Complete Randomization" is active

#### Starchip Costs Group (Right Panel) 
- **Min/Max Cost**: Cost ranges (0-999999) for starchip randomization
- Only enabled when "Randomize Starchip Costs" is active

### Settings Tab

Output and file naming configuration:

#### Options Group
- **Seed**: Include seed value in output filename
- **Date**: Include current date in output filename  
- **Options**: Include randomization settings summary in filename
- **Spoiler files**: Generate detailed spoiler files showing all changes made
- **Example**: Live preview of filename format based on current settings

### Credits/Help Tab
- Contains application information, credits, and usage instructions
- Links to project repository and documentation

## Backend Systems

The backend consists of specialized randomization services orchestrated by the DataScrambler class.

### DataScrambler (Main Orchestrator)

**File**: `FMLib\Randomizer\DataScrambler.cs`

The central coordination class that manages the entire randomization process.

#### Key Properties
- `List<Card> CardInfo`: Complete card database (722 cards)
- `List<Duelist> DuelistInfo`: Duelist information and configurations  
- `List<Fusion> Fusions`: All fusion combinations in the game

#### Core Methods

**Data Loading**
- `LoadDataFromSlus()`: Reads card data, duelist info, and fusion tables from SLUS_014.11 file
- `LoadDataFromWaMrg()`: Loads additional game data from WA_MRG.MRG file
- `PreloadData()`: Initializes data structures and builds lookup caches

**Randomization Orchestration**
- `PerformScrambling()`: Main entry point that coordinates all randomization services based on Static flags
- `RandomizeFusions()`: Delegates fusion randomization to FusionsRandomizationService
- `RandomizeCardInfo()`: Delegates card stat randomization to CardStatsRandomizationService
- `RandomizeCardDrops()`: Delegates drop table randomization to CardDropsRandomizationService  
- `RandomizeDuelistDecks()`: Delegates deck randomization to DuelistDeckRandomizationService

**Utility Methods**
- `BuildLookupCachesFromStaticCards()`: Creates performance-optimized lookup tables
- `FindClosestByAttack()`: Locates cards with similar attack values
- `LowerBoundByAttack()`/`UpperBoundByAttack()`: Binary search utilities for sorted card lists
- `PickRandomFromRange()`/`PickRandomFromAll()`: Random selection with exclusion logic

**Output Generation**
- `WriteChangesToFile()`: Saves modified data back to game files
- `WriteFusionSpoilerFile()`: Generates fusion change summary  
- `WriteStarchipSpoilerFile()`: Documents cost modifications
- `WriteDropsSpoilerFile()`: Reports drop rate changes
- `WriteHtmlFusionSpoilerFile()`: Creates HTML-formatted spoiler reports

### CardStatsRandomizationService

**File**: `FMLib\Randomizer\CardStatsRandomizationService.cs` 

Handles randomization of card statistics and properties.

#### Core Method: `Randomize()`
Processes all 722 cards with the following randomization options:

**Attack/Defense Randomization**
- **Stats by Totals Mode**: Preserves total ATK+DEF while redistributing values
  - Calculates percentage variance within configured bounds
  - Randomly splits delta between attack and defense
  - Applies maximum multiplier caps to prevent extreme values
  - Maintains minimum values of 0
- **Simple Random Mode**: Assigns completely random values within min/max ranges

**Card Properties**
- **Attributes**: Random values 1-14 when `Static.GlitchAttributes` enabled
- **Guardian Stars**: Random pairs 1-24 each when `Static.RandomGuardianStars` enabled  
- **Types**: Random values 1-24 when `Static.RandomTypes` enabled
- **Equipment**: Adds 0-19 random equipment relationships when `Static.RandomEquips` enabled
- **Starchip Costs**: Applies cost range to all cards when `Static.RandomStarchips` enabled (processed once)

#### Logging
Comprehensive logging of all changes with before/after values for debugging and verification.

### FusionsRandomizationService  

**File**: `FMLib\Randomizer\FusionsRandomizationService.cs`

Manages fusion table randomization with both random and intelligent modes.

#### Type-Based Caching
- `BuildTypeCaches()`: Creates type-indexed card lists for efficient lookups
- `EnsureTypeCaches()`: Lazy initialization of lookup structures
- Maintains both unsorted and attack-sorted lists per card type

#### Core Method: `RandomizeFusions()`

**Pure Random Mode** (`Static.RandomFusions`)
- Assigns completely random material and result card IDs
- Respects ID bounds based on `Static.HighId` and `Static.CardCount` settings

**French Vanilla Mode** (`Static.RandomFusionsFrenchVanilla`)
- Uses intelligent selection via `FrenchVanillaUtils.ChooseReplacementForFusion()`
- Considers original result card properties for similar replacements
- Optionally incorporates fusion material types when `Static.UseFvFusionMaterialTypes` enabled
- Provides detailed logging with case classification

### CardDropsRandomizationService

**File**: `FMLib\Randomizer\CardDropsRandomizationService.cs`

Randomizes duelist card drop tables with rate management.

#### Drop Table Structure
Each duelist has three drop categories:
- **BcdPow**: Battle City Duelist Power drops
- **SaPow**: Single Ante Power drops  
- **SaTec**: Single Ante Technique drops

#### Core Method: `Randomize()`
- Processes all 39 duelists
- Distributes exactly 2048 total drop rate across three categories
- Respects min/max drop rate ranges
- Supports both pure random and French Vanilla modes

**Rate Management Algorithm**
1. Randomly selects three card indices (0-721)
2. Generates random rate within configured bounds
3. Ensures total rates don't exceed 2048
4. Adjusts final rate to reach exactly 2048 total
5. Applies French Vanilla mapping if enabled

**French Vanilla Integration**
- Uses `MapWithLogging()` to apply intelligent card selection
- Delegates to `FrenchVanillaUtils.ChooseReplacementForFusion()` for replacement logic
- Provides detailed logging of original→replacement mappings

### DuelistDeckRandomizationService

**File**: `FMLib\Randomizer\DuelistDeckRandomizationService.cs` 

Randomizes duelist deck compositions while maintaining fixed deck sizes.

#### Deck Structure  
- Each duelist deck contains exactly 2048 cards
- Cards are represented as counts per card ID (0-721 indices)
- Deck array: `int[722]` where `Deck[i]` = count of card `i+1`

#### Core Method: `Randomize()`
**Deck Generation Process**
1. Clears existing deck counts for all duelists
2. For each of 2048 deck slots:
   - Randomly selects card index (0-721)
   - Applies French Vanilla mapping if enabled
   - Increments count for selected card
3. Results in varied card distributions across deck slots

**French Vanilla Integration**
- Uses same `MapWithLogging()` pattern as drops service
- Applies intelligent card selection to maintain thematic consistency
- Provides case-by-case logging of selection decisions

### ImagePatcher

**File**: `FMLib\Randomizer\ImagePatcher.cs`

Handles disc image modification and output generation.

#### Core Functionality
**Disc Image Processing**
- Reads ISO/BIN disc images using custom directory traversal
- Locates SLUS_014.11 and WA_MRG.MRG files within disc structure
- Extracts and replaces game files with randomized versions

**File Operations**
- `PatchImage()`: Main patching method that coordinates file replacement
- `ListDirectories()`: Recursive directory traversal for disc image navigation
- Size validation ensures modified files match original dimensions

**Output Generation**
- Creates new .bin/.cue pair with randomizer-specific filename
- Preserves original disc structure while updating game data
- Handles both copy and move operations based on source type

## Data Models

The core data structures represent Yu-Gi-Oh Forbidden Memories game entities.

### Card Model

**File**: `FMLib\Models\Card.cs`

The primary data structure representing individual Yu-Gi-Oh cards.

#### Core Properties
- `int Id`: Unique card identifier (1-722)
- `string Name`: Card display name
- `string Description`: Card effect description
- `int Attack`: Attack points value
- `int Defense`: Defense points value
- `int Level`: Card level/rank
- `int Attribute`: Card attribute (numeric code 1-14)
- `int Type`: Card type (numeric code 1-24)
- `int GuardianStar1/GuardianStar2`: Guardian star pair (numeric codes 1-24)

#### Relationship Properties
- `List<Fusion> Fusions`: All fusion combinations where this card is material
- `List<int> Equips`: List of equipment card IDs that can be equipped
- `Ritual Rituals`: Ritual card information if applicable
- `Starchips Starchip`: Cost and password information

#### JSON Serialization Support
Uses DataContract attributes for JSON compatibility:
- `[DataMember(Name = "cardId")]`: Maps to Id property
- `[DataMember(Name = "cardName")]`: Maps to Name property
- String representations for attributes/types/guardian stars
- `OnDeserialized` callback populates Starchip nested object

### Duelist Model

**File**: `FMLib\Models\Duelist.cs`

Represents computer opponents in the game.

#### Properties
- `int Id`: Duelist identifier from JSON data
- `string Name`: Duelist display name
- `int HandSize`: Starting hand size for duels
- `int[] Deck`: Array of 722 card counts (Deck[i] = count of card i+1)
- `Rank Drop`: Drop table data structure

#### Data Population
- Basic info loaded from JSON (ID, name, hand size)
- Deck and drop data populated from binary game files
- Deck array represents card distribution across 2048 total cards

### Fusion Model

**File**: `FMLib\Models\Fusion.cs`

Represents card fusion combinations and results.

#### Properties
- `int FusionId`: Unique fusion record identifier
- `int Cards1`: First material card ID  
- `int Cards2`: Second material card ID
- `int Result`: Resulting fusion card ID

#### Usage Patterns
- Each Card contains a List<Fusion> for all combinations using that card as material
- Randomization services modify Cards2 and Result properties
- Original Cards1 (parent card) typically remains unchanged

### Supporting Models

#### Rank Model
**File**: `FMLib\Models\Rank.cs`
Represents duelist drop tables with three categories:
- `int[] BcdPow`: Battle City Duelist Power drops (722 elements)
- `int[] SaPow`: Single Ante Power drops (722 elements)  
- `int[] SaTec`: Single Ante Technique drops (722 elements)
- Drop rates sum to exactly 2048 across all categories

#### Starchips Model  
**File**: `FMLib\Models\Starchips.cs`
Card cost and password information:
- `int Cost`: Starchip purchase cost
- `int Password`: Numeric password for card entry
- `string PasswordStr`: String representation of password

#### Ritual Model
**File**: `FMLib\Models\Ritual.cs`  
Ritual card specifications:
- Contains ritual-specific game data
- Less commonly used in randomization

#### IsoFile Model
**File**: `FMLib\Models\IsoFile.cs`
Helper for disc image processing:
- File offset and size information
- Directory structure navigation support

## Utility Classes

Supporting infrastructure that enables the randomization system.

### Static (Configuration Hub)

**File**: `FMLib\Utility\Static.cs`

Central configuration class that coordinates all randomization settings and shared data.

#### Randomization Feature Flags
**Fusion System**
- `bool RandomFusions`: Enable pure random fusion assignment
- `bool RandomFusionsFrenchVanilla`: Enable intelligent fusion randomization
- `bool UseFvFusionMaterialTypes`: Consider material types in French Vanilla mode
- `int FusionThresholdPercent`: Attack similarity window (0-100%, default 25)
- `bool GlitchFusions`: Allow fusion results with IDs > 722

**Card Properties**
- `bool RandomAttributes`: Randomize card attributes (1-14 range)
- `bool GlitchAttributes`: Allow attribute randomization
- `bool RandomTypes`: Randomize card types (1-24 range)
- `bool RandomGuardianStars`: Randomize guardian star pairs
- `bool GlitchGuardianStars`: Allow potentially glitchy guardian star values

**Card Statistics**  
- `bool RandomAtkdef`: Enable simple ATK/DEF randomization
- `bool RandomStatsByTotals`: Enable stats-by-totals mode
- `int RandomStatVariance`: Percentage variance for total stats (default 20)
- `decimal MaximumStatVariance`: Maximum individual stat multiplier (default 2.0). Supports fractional values (e.g., 1.5).

**Collection Systems**
- `bool RandomCardDrops`: Enable drop table randomization
- `bool RandomDropsFrenchVanilla`: Apply French Vanilla to drops
- `bool RandomDecks`: Enable duelist deck randomization  
- `bool RandomDecksFrenchVanilla`: Apply French Vanilla to decks

**Equipment and Costs**
- `bool RandomEquips`: Randomize equipment relationships
- `bool RandomStarchips`: Randomize starchip costs

#### Shared Data Arrays
- `Card[] Cards`: Global array of all 722 cards
- `Duelist[] Duelist`: Array of all 39 duelists
- `int CardCount`: Total number of cards in system

#### File Path Management
- `string GameBinPath`: Path to game directory
- `string SlusPath`: Path to SLUS_014.11 file
- `string WaPath`: Path to WA_MRG.MRG file  
- `string IsoPath`: Path to disc image file
- `string RandomizerFileName`: Output filename template

#### Character Mapping
- `Dictionary<byte, char> Dict`: Binary-to-text character mapping
- `Dictionary<char, byte> RDict`: Reverse character mapping

### FrenchVanillaUtils (Intelligent Selection)

**File**: `FMLib\Utility\FrenchVanillaUtils.cs`

The "French Vanilla" features aim to offer an experience that is similar to vanilla in challenge level, 
mechanics, and knowledge, but add significant randomization to the main aspects of the game. The goal is to
provide a randomized game experience that players who are familiar with the vanilla game can play without needing
to look at the spoiler log to understand how to make fusions, where to farm for cards, what duelists are 
challenging, etc. Of course, since this is still a randomizer, we want to also introduce changes. Thus, the randomization
for these features takes place within a threshold and within the same type (or material types if none in the same
type are with the threshold for fusions). As a backup, the randomization works randomly across all cards in the same threshold.

The threshold logic uses attack unless the defense at least 50% more than the attack, in which case it uses the defense 
as the stat to do the logic.

#### Equip and Magic Card Exclusion

As of the latest update, all French Vanilla randomization services now exclude Equip and Magic type cards from randomization. 
This ensures that equipment cards and magic/spell cards maintain their original functionality and balance. When the French 
Vanilla logic encounters a card with TypeName "Equip" or "Magic", it immediately returns the original card without applying 
any randomization logic. This behavior applies to:

- **Fusion Randomization**: Equip and Magic cards as fusion results are not randomized
- **Card Drop Randomization**: Equip and Magic cards in drop tables maintain their original positions  
- **Duelist Deck Randomization**: Equip and Magic cards in duelist decks are not replaced
- **Card Stats Randomization**: Equip and Magic cards retain their original attack, defense, and other stats

This exclusion helps preserve game balance by keeping utility cards (Equips) and spell effects (Magic) consistent with 
vanilla gameplay expectations while still allowing randomization of monster cards and other card types.

#### Core Algorithm: `ChooseReplacementForFusion()`

**Four-Tier Fallback System**

1. **Case 1 - Same Type in Range**:
   - If the defense stat of the card is at least 50% greater or more than the attack, use defense instead of attack
   - Searches for cards of the same type within attack window
   - Uses pre-sorted type caches for efficiency
   - Excludes original card from selection

2. **Case 2.5 - Material Types in Range** (Optional):
   - When `Static.UseFvFusionMaterialTypes` enabled
   - Considers fusion material card types
   - Searches within same attack window
   - Only applies to fusion randomization

3. **Case 3 - Any Type in Range**:
   - Searches all card types within attack window
   - Maintains attack similarity without type constraint
   - Fallback when same-type options unavailable

4. **Case 4 - Fully Random**:
   - Pure random selection when no suitable candidates found
   - Final fallback to ensure algorithm always returns result

#### Attack Window Calculation
- `ComputeAttackWindow()`: Calculates min/max attack range
- Uses `Static.FusionThresholdPercent` for window size
- Formula: `±(attack * percent/100)` with minimum bounds of 0

#### Utility Methods
- `MapIndexThroughFrenchVanilla()`: Applies French Vanilla to array indices
- Provides case labeling for debugging and logging
- Supports both fusion-specific and general card replacement scenarios

### FMRandomizationUtils (Core Helpers)

**File**: `FMLib\Utility\FMRandomizationUtils.cs`

Fundamental algorithms supporting all randomization operations.

#### Binary Search Functions
- `LowerBoundByAttack()`: Finds first card with attack >= target
- `UpperBoundByAttack()`: Finds first card with attack > target
- Operates on attack-sorted card lists for O(log n) performance
- Essential for French Vanilla range operations

#### Random Selection with Exclusion
- `PickRandomFromRange()`: Selects random card from sorted range
  - Tries random selection up to 8 times for efficiency
  - Falls back to linear search if needed
  - Excludes specified card ID to prevent self-selection
  
- `PickRandomFromAll()`: Selects from entire card pool
  - Similar exclusion logic for global selection
  - Used as final fallback in French Vanilla algorithm

### Supporting Utilities

#### Logger
**File**: `FMLib\Utility\Logger.cs` (5KB)
- Centralized logging system for debugging and verification
- Used extensively by all randomization services
- Provides detailed before/after change tracking

#### DataSerializationService  
**File**: `FMLib\Utility\DataSerializationService.cs` (5KB)
- Handles JSON serialization/deserialization
- Manages loading of data files from FMLib\Data
- Supports DataContract-based model serialization

#### FusionIndex
**File**: `FMLib\Utility\FusionIndex.cs` (3KB) 
- Creates indexed lookups for fusion data
- Provides `FusionToResult` and `FusionToOther` mappings
- Auto-discovers and loads fusions.json data

#### NumberHandler
**File**: `FMLib\Utility\NumberHandler.cs` (8KB)
- Binary data manipulation utilities  
- Supports byte array operations for game file processing
- Used by DataScrambler for low-level data operations

#### Meta
**File**: `FMLib\Utility\Meta.cs` (728 bytes)
- Version information and metadata
- Application build and version tracking

## Data Files

The application uses JSON files for game data and configuration stored in `FMLib\Data`.

### Core Data Files

#### cardinfo.json (509KB)
Complete database of all 722 Yu-Gi-Oh Forbidden Memories cards.

**Structure**:
- Array of card objects with properties:
  - `cardId`: Unique identifier (1-722)
  - `cardName`: Display name
  - `description`: Card effect text
  - `attack`/`defense`: Stat values
  - `level`: Card level
  - `attribute`/`type`/`guardianStar1`/`guardianStar2`: String representations
  - `password`: Card password for game entry
  - `starchipCost`: Purchase cost

**Usage**: Loaded by DataSerializationService, populates Static.Cards array

#### fusions.json (2.9MB) 
Complete fusion combination database containing all material→result mappings.

**Structure**:
- Array of fusion objects:
  - `fusionCardId`: Unique fusion identifier  
  - `material1`: First material card ID
  - `material2`: Second material card ID
  - `result`: Resulting card ID

**Usage**: 
- Loaded by FusionIndex for lookup optimization
- Modified by FusionsRandomizationService during randomization
- Critical for fusion system functionality

#### duelistinfo.json (3.6KB)
Information about all 39 computer opponents.

**Structure**:
- Array of duelist objects:
  - `duelistId`: Unique identifier
  - `duelist`: Display name
  - `handSize`: Starting hand size for duels

**Usage**: 
- Populates basic Duelist object properties
- Deck and drop data loaded separately from binary files

#### droppool.json (1.7MB)
Comprehensive drop rate data for all duelists.

**Structure**: 
- Drop rate mappings for BcdPow/SaPow/SaTec categories
- Rate values that sum to 2048 per duelist
- Card ID associations for drop calculations

**Usage**: 
- Reference data for drop rate validation
- Used by CardDropsRandomizationService

#### equipinfo.json (353KB)
Equipment relationship data between cards.

**Structure**:
- Equipment associations and compatibility rules
- Card ID relationships for equipment system

**Usage**: 
- Populates Card.Equips lists
- Modified by equipment randomization features

#### ritualinfo.json (3.3KB)
Ritual card specifications and requirements.

**Structure**: 
- Ritual card definitions
- Special summoning requirements

**Usage**: 
- Populates Card.Rituals properties  
- Less frequently modified during randomization

### Supporting Files

#### CharacterTable.txt (511 bytes)
Character encoding mapping for binary data conversion.

**Structure**:
- Byte-to-character mappings
- Used for text extraction from game files

**Usage**:
- Populates Static.Dict and Static.RDict dictionaries
- Essential for SLUS/MRG file text processing

### Data Loading Architecture

**Initialization Flow**:
1. DataSerializationService loads JSON files
2. Static arrays populated with deserialized data
3. Binary game files (SLUS/MRG) provide runtime data
4. Lookup caches built for performance optimization

**Data Relationships**:
- Cards reference Fusions through List<Fusion> property
- Duelists reference Cards through deck arrays and drop tables  
- Equipment creates many-to-many relationships between cards
- All relationships preserved during randomization with modifications

## Build and Deployment

### Build Configuration

**Solution Structure**: `FM_CardScrambler.sln`
- Multi-project solution with interdependencies
- ScramblerUI references FMLib for core functionality
- FMScrambler_Proto references FMLib for testing
- FMTests references FMLib for validation

**Target Frameworks**:
- FMLib: .NET Framework 4.5.2
- ScramblerUI: .NET Framework 4.5.2  
- FMScrambler_Proto: .NET Framework 4.6.2
- FMTests: .NET Framework (test-compatible version)

### Build Methods

#### Visual Studio/Rider
1. Open `FM_CardScrambler.sln`
2. Restore NuGet packages (automatic)
3. Build → Build Solution
4. Set ScramblerUI as startup project
5. Run/Debug as needed

#### MSBuild Command Line
```cmd
# From Developer Command Prompt
nuget restore FM_CardScrambler.sln
msbuild FM_CardScrambler.sln /p:Configuration=Release
```

#### Automated Scripts
- `build.cmd`: Windows batch script (defaults to Release|AnyCPU)
- `build.ps1`: PowerShell script with additional options
  ```powershell
  powershell -ExecutionPolicy Bypass -File .\build.ps1 -Configuration Release -Platform AnyCPU -Zip
  ```

### Output Files

**Primary Outputs**:
- `ScramblerUI\bin\Release\FMScrambler.exe`: Main application executable
- `FMLib\bin\Release\FMLib.dll`: Core library
- `FMScrambler_Proto\bin\Release\FMScrambler_Proto.exe`: Console utilities

**Distribution Structure**:
```
dist\Release\
├── FMScrambler\
│   ├── FMScrambler.exe
│   ├── FMLib.dll
│   ├── Data\           # JSON data files
│   └── Dependencies    # Third-party libraries
├── FMScrambler_Proto\
└── FMLib\
```

### Dependencies

**NuGet Packages**:
- MahApps.Metro: WPF UI framework
- Xceed WPF Toolkit: Extended WPF controls
- Newtonsoft.Json: JSON serialization (if used)

**System Requirements**:
- Windows (recommended for PowerShell build scripts)
- .NET Framework 4.5.2+ runtime
- Visual Studio 2019+ or JetBrains Rider for development

### Deployment Considerations

**Data File Packaging**:
- JSON files in FMLib\Data must be included in distribution
- Mark as "Content" in project files if needed
- Application searches for data files relative to executable

**Configuration**:
- Static class provides runtime configuration
- No external config files required
- Settings managed through UI and persisted in ViewModel

**Distribution**:
- Single executable with supporting DLLs
- Portable deployment (no installation required)
- Data files must accompany executable for proper operation


### Internal Refactor (2025-09-03)
- FrenchVanillaUtils.ChooseReplacementForFusion: consolidated duplicated Attack vs Defense branches into unified helpers, avoiding delegates/lambdas.
  - Helpers added: TryGetSortedByType, LowerBound, UpperBound, PickRandomFromRangeByStat, GetCardStat, GetCandidatesAnyType, GetCandidatesForTypesFromAllCards, AddCandidatesFromSortedRange.
- Behavior unchanged; public API unchanged. Improves readability and maintainability.


## Testing

FMTests is a console-style test harness that discovers [TestClass]/[TestMethod] tests via reflection and executes them. It is built as an executable (OutputType Exe), so you run tests by building the solution and launching the FMTests executable.

Ways to run the tests:
- Visual Studio / Rider:
  - Set the FMTests project as the Startup Project and Run (or Ctrl+F5). The console will print [PASS]/[FAIL] lines and a summary.
- PowerShell (Release build):
  - msbuild FM_CardScrambler.sln /p:Configuration=Release
  - .\FMTests\bin\Release\FMTests.exe
- PowerShell (Debug build):
  - msbuild FM_CardScrambler.sln /p:Configuration=Debug
  - .\FMTests\bin\Debug\FMTests.exe
- Using the provided build script (Release):
  - powershell -ExecutionPolicy Bypass -File .\build.ps1 -Configuration Release -Platform AnyCPU
  - .\FMTests\bin\Release\FMTests.exe

Notes:
- Because FMTests is a self-hosted console runner (not using VS Test Adapters), IDE test explorers or generic runners may not detect these tests. Execute the FMTests.exe directly to run the suite.
- The test output includes per-test status and an aggregate result line, for example: [RESULT] Total: 27, Passed: 27, Failed: 0.
