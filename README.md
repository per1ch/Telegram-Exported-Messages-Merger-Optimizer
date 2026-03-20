# 🚀 Telegram Exported-Messages Merger & Optimizer

A high-performance C# utility designed to process, merge, and clean fragmented Telegram Desktop HTML exports. This tool transforms a folder full of `messages1.html`, `messages2.html`, etc., into a single, structured, and machine-readable JSON dataset.

## 📖 Overview

When you export a long chat history from Telegram Desktop, it splits the history into multiple HTML files. These files are difficult to analyze and often contain "noise" (like stickers) or fragmented message blocks. 

**This tool solves that.** It parses the HTML DOM, maintains sender context, and merges consecutive messages into single entries for cleaner data analysis or LLM training.

---

## ✨ Key Features

* **🔢 Smart Sorting:** Automatically detects and sorts files numerically (e.g., `messages10.html` correctly follows `messages9.html`), ensuring chronological integrity.
* **🧠 Message Grouping:** Concatenates consecutive messages from the same sender into a single text block separated by newlines, reducing data fragmentation.
* **🧹 Clutter Removal:** Automatically filters out stickers and non-textual elements to keep your dataset focused on conversation.
* **👤 Context Preservation:** Smartly identifies the sender even when Telegram's HTML hides the "From" name on consecutive message bubbles.
* **📅 Date Tracking:** Extracts and attaches the correct date and time to every message entry.
* **🌍 UTF-8 Ready:** Full support for Cyrillic and international characters with proper JSON escaping.

---

## 🛠 Technical Stack

* **Language:** C# / .NET
* **Parsing:** [HtmlAgilityPack](https://html-agility-pack.net/)
* **Serialization:** `System.Text.Json`

---

## 🚀 Getting Started

### Prerequisites
* [.NET 6.0 SDK](https://dotnet.microsoft.com/download) or newer.
* The `HtmlAgilityPack` NuGet package.

### Installation
1. Clone the repository:
   ```bash
   git clone [https://github.com/your-username/TelegramExportMerger.git](https://github.com/your-username/TelegramExportMerger.git)
