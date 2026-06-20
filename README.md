# QD — Query with Index (Console)

**Author:** M. Emre TURHAN (meturhan@hotmail.com)  
**Year:** ~2008–2009  
**Language:** C# (.NET 2.0)  
**Platform:** Console Application

## Overview

QD (**Q**uery with in**D**ex) is a C# console application that performs indexed lookups on structured binary data files. It reads a pre-built index file (serialized binary search tree) and a format specification file, then uses the index to quickly locate and display records matching a specific key value.

This is the query counterpart of the [dosya-yapisi](https://github.com/meturhan/dosya-yapisi) (Create Index) project. Both projects share the same data structure classes (`IndexStructure`, `BinaryTreeNode`, `PointerBlock`, `FormatFile`).

## How It Works

### Current Implementation
The current source code is a stub/skeleton with hardcoded file paths and a basic `Find()` method that returns a dummy `PointerBlock`. The project demonstrates the intended architecture for a full index-based query system.

### Classes

#### IndexStructure (`IndexStructure.cs`)
The core index data structure — a **Binary Search Tree (BST)** where each node maps a key value to file positions.

**Methods:**
- `Add(int val, long place)` — Inserts a key and file position into the BST
- `Find(int val)` — Searches for a key and returns the associated `PointerBlock` (returns dummy data in current implementation)
- `WriteIntoFile(string file)` — Serializes the index to disk using `BinaryFormatter`
- `ReadFromFile(string file)` — Deserializes the index from disk

#### BinaryTreeNode (`BinaryTreeNode.cs`)
A node in the binary search tree:
- `value` — The key value
- `left` / `right` — Child node references
- `block` — Associated `PointerBlock` with file positions

#### PointerBlock (`PointerBlock.cs`)
A block of file pointers (disk offsets) for records matching a specific key:
- `pointerList` — Array of `long` values (file positions)
- `link` — Overflow block for handling multiple records with the same key
- `Insert(long place)` — Adds a file pointer to the block

#### FormatFile (`FormatFile.cs`)
Reads and parses the format specification file:
- `readIt(string formatFile)` → `string[,]` matrix of field definitions

#### Program (`Program.cs`)
Main entry point stub with hardcoded test paths.

### Index Architecture

```
                    Binary Search Tree
                    ┌─────────────────┐
                    │  Root Node      │
                    │  value: 42      │──── PointerBlock ───> [ptr1, ptr2] ──> link ──> ...
                    │ /             \ │
                    └─────────────────┘
                    /                 \
             ┌──────────┐        ┌──────────┐
             │ 17       │        │ 99       │
             │ ...      │        │ ...      │
             └──────────┘        └──────────┘
```

The index uses a BST for key-based lookups. Each tree node has a `PointerBlock` — a fixed-size array of disk offsets pointing to records in the data file. When a PointerBlock fills up, it creates a linked overflow block. This allows efficient retrieval of all records matching a given key value.

### Serialization

The entire index structure (tree + pointer blocks) is serialized/deserialized using .NET's `BinaryFormatter`:
```csharp
BinaryFormatter bf = new BinaryFormatter();
bf.Serialize(new FileStream(file, FileMode.OpenOrCreate), this);
```

This allows the index to be built once and reused for multiple query sessions.

### Intended Query Flow

1. Load format file to understand record structure (field names, types, sizes)
2. Load serialized index from disk
3. Search index for the target key value
4. Follow the pointer chain to find all matching records
5. Seek to each record position in the data file
6. Read and display each field of matching records

## Format File

Same CSV-like format as other projects in this suite:
```
Gamer,String,10,4-6,"******"
Score,Integer,5,10000-1000000
Date,String,10,"2008****##"
```

## How to Build

Open `Q_D.sln` in Visual Studio 2005/2008 or later. Build and run. Target framework: .NET 2.0.

## See Also

- [dosya-yapisi](https://github.com/meturhan/dosya-yapisi) — The Create Index counterpart with the same data structure classes and a more complete implementation
- [rafige-random-generator](https://github.com/meturhan/rafige-random-generator) — Generates the data files this index queries
- [dosya-1-generator](https://github.com/meturhan/dosya-1-generator) — C++ data file generator
