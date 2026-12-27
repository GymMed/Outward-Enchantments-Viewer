<h1 align="center">
    Outward Enchantments Viewer
</h1>
<br/>

<div align="center">
    <img src="https://raw.githubusercontent.com/GymMed/Outward-Enchantments-Viewer/refs/heads/main/preview/images/Vanilla.png" alt="Vanilla style equipment enchantment descriptions."/>
</div>

<details>
    <summary align="center">Pictures</summary>
<div align="center">
  <img src="https://raw.githubusercontent.com/GymMed/Outward-Enchantments-Viewer/refs/heads/main/preview/images/1.png" alt="Outward added item enchantments description."/>
  <img src="https://raw.githubusercontent.com/GymMed/Outward-Enchantments-Viewer/refs/heads/main/preview/images/3.png" alt="Outward added enchantment properties description."/>
</div>
</details>

<div align="center">
	<a href="https://thunderstore.io/c/outward/p/GymMed/Enchantments_Viewer/">
		<img src="https://img.shields.io/thunderstore/dt/GymMed/Enchantments_Viewer" alt="Thunderstore Downloads">
	</a>
	<a href="https://github.com/GymMed/Outward-Enchantments-Viewer/releases/latest">
		<img src="https://img.shields.io/thunderstore/v/GymMed/Enchantments_Viewer" alt="Thunderstore Version">
	</a>
	<a href="https://github.com/GymMed/Outward-Mods-Communicator/releases/latest">
		<img src="https://img.shields.io/badge/Mods_Communicator-v1.2.0-99cc00" alt="Min Mods Communicator Version">
	</a>
	<a href="https://github.com/GymMed/Outward-Inventory-Scroll-Fix/releases/latest">
		<img src="https://img.shields.io/badge/Inventory_Scroll_Fix-v1.0.0-e67e22" alt="Min Inventory Scroll Fix Version">
	</a>
	<a href="https://github.com/GymMed/Outward-Enchantment-Filter-Fix/releases/latest">
		<img src="https://img.shields.io/badge/Enchantment_Filter_Fix-v1.0.0-3498db" alt="Min Enchantment Filter Fix Version">
	</a>
</div>

Outward mod that provides additional descriptions for items and enchantments.

<details>
    <summary>Enchantment Descriptions</summary>

*Enchantments provide item type and enchantment descriptions*<br>
![Picture](https://raw.githubusercontent.com/GymMed/Outward-Enchantments-Viewer/refs/heads/main/preview/images/3.png)
</details>

<details>
    <summary>Item Descriptions</summary>

*Enchantable items provide list of all compatible enchantments you have on your character and missing ones. Enchantments with a number in parentheses (e.g., (2)) show how many enchantments you currently have on your character.*<br>
![Picture](https://raw.githubusercontent.com/GymMed/Outward-Enchantments-Viewer/refs/heads/main/preview/images/4.png)
</details>

<details>
    <summary>Item Detailed Descriptions</summary>

*Depending on your config settings your enchantable items can have calculations and effects on each enchantment description.*<br>
![Calculations picture](https://raw.githubusercontent.com/GymMed/Outward-Enchantments-Viewer/refs/heads/main/preview/images/5.png)
</details>

<details>
    <summary>Vanilla Stat Rows</summary>

*Equipment enchantments can be displayed using the game's vanilla stat row/icon style (default).*<br>
<img src="https://raw.githubusercontent.com/GymMed/Outward-Enchantments-Viewer/refs/heads/main/preview/images/Vanilla.png" alt="Vanilla style equipment enchantment descriptions."/>
</details>

## Why use this mod?

Do you find yourself constantly switching between **Outward** and the [Outward Wiki](https://outward.fandom.com/wiki/Outward_Wiki)? 
Tired of **alt-tabbing** and letting your browser consume unnecessary system resources just to find information that should already be available in-game?  

The **Outward Enchantments Viewer Mod** has you covered!  

### Features:

1. **Vanilla-style stat rows (default)** – Displays equipment enchantment stats using the game’s built-in stat row/icon UI style.
2. **Detailed Enchantment Descriptions** – Enchantments now display both their bonuses and drawbacks (optional calculated `base => final` text mode).  
3. **Enchantment Availability Count** – Item descriptions indicate the total number of enchantments available for that item.  
4. **Inventory Compatibility Tracking** – Item descriptions show how many compatible enchantments exist in your inventory.  
5. **Enchantment Listing** – All enchantments that can be applied to the item are listed in the description.  
6. **Dynamic Enchantment Descriptions** – The system retrieves enchantment details from other mods, ensuring comprehensive and up-to-date descriptions.  
7. **Adaptive Item Descriptions** – Item descriptions dynamically update by gathering information from other mods about available enchantments.  
8. **Scroll/Filter Fixes moved to separate mods** – For item-details scrolling and the vanilla Filter recipe fix, use [Outward Inventory Scroll Fix](https://thunderstore.io/c/outward/p/GymMed/Outward_Inventory_Scroll_Fix/) and [Outward Enchantment Filter Fix](https://thunderstore.io/c/outward/p/GymMed/Outward_Enchantment_Filter_Fix/) (not integrated into this mod, so other mods can reuse/replace them). 
9. **[Custom Enchantment Descriptions](#how-to-create-personalized-enchantment-descriptions)** – Allows players to define their own enchantment descriptions through XML, which are then loaded into the game for a personalized experience. 
<details>
    <summary>Modders can insert their xml file through <a href="https://thunderstore.io/c/outward/p/GymMed/Mods_Communicator/">ModsCommunicator</a>.</summary>
Example:<br>
<code>using OutwardModsCommunicator.EventBus;
...
public static void PublishEnchantmentDescriptions()
{
    var payload = new EventPayload
    {
        ["filePath"] = "filePath/fileName.xml",
    };
    EventBus.Publish("gymmed.outward_enchantments_viewer_*", "LoadCustomEnchantmentsDescriptionsXml", payload);
}</code>
</details>

10. **[Configurable Display Settings](#configurable-display-settings)** – Control how enchantment information is displayed.

## Dependencies

Required:

- [BepInEx](https://thunderstore.io/c/outward/p/BepInEx/BepInExPack_Outward/)
- [SideLoader](https://thunderstore.io/c/outward/p/sinai-dev/SideLoader/)
- [Mods Communicator](https://thunderstore.io/c/outward/p/GymMed/Mods_Communicator/) (`gymmed.outward_mods_communicator`) – used for inter-mod/custom XML loading.

Recommended (separate mods, not integrated into this mod):

- [Outward Inventory Scroll Fix](https://thunderstore.io/c/outward/p/GymMed/Outward_Inventory_Scroll_Fix/) (`gymmed.outward_inventory_scroll_fix`) – fixes item-details scrolling in increments in vanilla menus.
- [Outward Enchantment Filter Fix](https://thunderstore.io/c/outward/p/GymMed/Outward_Enchantment_Filter_Fix/) (`gymmed.outward_enchantment_filter_fix`) – fixes vanilla Filter recipe data.

## Calculations explanation

<details>
    <summary>base value => final value</summary>

*Detailed equipment enchantment descriptions provide calculations. Base value shows current item stat value. Final value shows stat changes after enchanting it. Symbol `=>` symbolizes change/shift. You can change if you need this kind of information through config settings:`ShowDetailedOwnedEnchantments`, `ShowDetailedUnownedEnchantments`.*<br>
![Calculations picture](https://raw.githubusercontent.com/GymMed/Outward-Enchantments-Viewer/refs/heads/main/preview/images/5.png)
</details>

## <a id="#configurable-display-settings"><a/>Configurable Display Settings

Control how enchantment information is displayed through `BepInEx\config\gymmed.outward_enchantments_viewer.cfg`. Customize the visibility of enchantment details using the following settings:
   - **ShowEnchantmentDescriptions** – Enable or disable detailed enchantment descriptions.  
   - **ShowEquipmentDescriptions** – Toggle the display of enchantments on equipment.  
   - **EquipmentEnchantmentDisplayMode** – Choose how equipment enchantment stats are displayed: `VanillaStatRows` (default, game-style stat rows/icons) or `DetailedText` (calculated `base => final` text).
   - **ShowAllAvailableEnchantmentsCountForEquipment** – Choose whether to show the total number of enchantments available for each piece of equipment.  
   - **ShowMissingEnchantmentsForEquipment** – Decide if missing enchantments for equipment should be displayed.  
   - **ShowDescriptionsOnlyForInventory** – Restrict enchantment descriptions to items currently in the player’s inventory, hiding details for items in shops.  
   - **ShowDetailedOwnedEnchantments** – Enables detailed own enchantments descriptions for equipment (DetailedText mode).  
   - **ShowDetailedUnownedEnchantments** – Enables detailed not own enchantments descriptions for equipment (DetailedText mode). 
   - **ShowInShopEnchantmentWithEquipmentType** – Enables enchantments in shop to show compatible equipment type. 

## <a id="#how-to-create-personalized-enchantment-descriptions"><a/>How to create personalized enchantment descriptions

To add custom enchantment descriptions, follow these steps:  

1. Copy the example file [`BepInEx\config\gymmed.Mods_Communicator\Enchantments_Viewer\PlayersCustomEnchantmentsDescriptions.example.xml`](./PlayersCustomEnchantmentsDescriptions.example.xml) and rename it to `PlayersCustomEnchantmentsDescriptions.xml`.  
2. Open the newly created file and add your custom enchantment descriptions by copying and modifying existing `<enchantment>` tags.  
3. You can find the IDs for vanilla enchantments in [`vanillaRecipesID.txt`](./vanillaRecipesID.txt).  
4. The `overwrite` attribute determines how your custom description interacts with existing ones:  
   - **`overwrite = true`** → Completely replaces the default enchantment description.  
   - **`overwrite = false`** → Adds your custom text as an addition to the existing description.  
5. To remove a custom description, simply delete the entire `<enchantment>` tag block from the XML file.  

This system allows for full customization, letting you personalize enchantment descriptions to fit your preferences.  

### If you liked the mod leave a star on [GitHub](https://github.com/GymMed/Outward-Enchantments-Viewer) it's free
