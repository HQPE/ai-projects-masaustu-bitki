# 🪴 ai-projects-masaustu-bitki: Saksı (Flowerpot)

A small pixel flowerpot in the corner of your desktop. The plant in it grows **in real time, over days**: it does well if you water it, turns yellow and droops if you forget it, and gets some sun when you take a break.

No installation needed: it runs with the PowerShell and .NET that come with Windows. The garden friend of [Simit](https://github.com/HQPE/ai-projects-masaustu-kedi) (cat).

> The menus are in Turkish. This page gives the English meaning.

![Four plants](docs/turler.png)

## ⚡ How to use

Double-click **`Saksi.vbs`**. The first time, you choose your plant. The pot appears at the bottom right of the screen, on top of the taskbar.

- Click the pot to open the **care panel**: Sula (Water), Gübre ver (Fertilize), Konuş (Talk), Topla (Pick).
- Drag the pot anywhere you like.
- To close it, right-click the icon at the bottom right and choose **Çıkış** (Exit).

> `Saksi.bat` does the same thing, but opens a console window for a moment. If Windows Terminal is your default console, an empty window can stay open, so `Saksi.vbs` is better.

## 🌱 Growing

![Growth stages](docs/buyume.png)

| Plant | What it is like |
|---|---|
| **Sardunya** (geranium) | A cutting from your grandmother's geranium. Needs a medium amount of water and opens red flowers (about 5 days). |
| **Fesleğen** (basil) | Grows fast but gets thirsty quickly. |
| **Kaktüs** (cactus) | Grows slowly and needs very little water; too much water upsets it. |
| **Deve tabanı** (monstera) | Grows big leaves; when it is grown up, the leaves get holes. |

- **Water:** It goes down over time. When it runs out, the plant stops growing and the leaves turn yellow and droop. The plant doesn't die; it gets better when you water it. Too much water turns the soil to mud and the plant doesn't grow for a few hours.
- **Time passes while the computer is off too**; when you open it, the time in between is counted.
- **Fertilizer:** once a day, moves growth forward by 3 hours.
- **Talk:** the plant answers you; a small growth bonus once an hour.
- **Break sun:** If you work for more than 40 minutes and then take a break of at least 5 minutes, the plant gets some sun and grows extra.
- **Picking flowers and new pots:** Your first flower unlocks an olive oil tin. Picking 3 flowers unlocks a blue tile pot.
- A sparkle and a sweet bell sound when it reaches a new stage; a small water drop and a notification when it is thirsty.
- The pot hides when a full-screen game or movie opens.

## ⚙️ Menu (icon at the bottom right)

Care panel, water, choose a pot, plant a new one, size, always on top, sounds, start with Windows, reset position.

Its state is saved in `%APPDATA%\SaksiMasaustu\durum.txt`. If there is a problem, the details go to `saksi-hata.log`.

## 🧠 How does it work?

- `saksi.ps1` builds `Saksi.cs` at start with the C# compiler that comes with Windows.
- The pot is a small window with a transparent background that doesn't take focus.
- All drawings and sounds are made with code, without files.

## License

MIT
