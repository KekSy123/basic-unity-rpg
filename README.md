# 🗡️ About the Game

This is an RPG prototype I originally built for my **high school diploma** back in **2021**.

It takes inspiration from games like **Diablo** and **RuneScape** and includes movement, combat, enemy AI, inventory, equipment, leveling, and more.

Now I also use it as a space to test my 3D models and I still update 
it occasionally and refine some of its core logic systems.

# Feautures
## Player Movement 
Click on the ground movement so the player moves to that spot using a **NavMeshAgent** inspired by Diablo movement.

## Drag & Drop Inventory
Player can pick up items and store them in the inventory. 
If the inventory is full, no more items can be added.
Items can be consumed or dragged into equipment slots to equip them.

## Experience System
Defeating enemies gives the player XP.
Once enough XP player level will increase. For each level player gets perk which currently has no effect.

## Enemy Spawns
Enemies appear through a simple spawner with a defined radius.
When the player enters the spawn range, the enemies will spawn.

## Enemy Behaviour
After spawning, enemies detect the player, chase him, and attack when they are close enough.
If the player runs too far away, the enemy stops following and returns to idle.

## Environment design
For the game and level design, I wanted something that felt realistic but still a bit magical and mystical. I ended up going with the idea of an abandoned forest surrounding a small town, with enemies lurking outside the safe area. The player would be able to explore the forest, fight enemies, and return to the town to accept quests. And it also gave me a chance to practice my own level design ideas.

- Designing the town:
<img width="400" alt="image" src="https://github.com/user-attachments/assets/8f384766-61fb-43a0-959f-71fb9c716149" />
<img width="400" alt="image" src="https://github.com/user-attachments/assets/78659803-3890-49c5-baa5-7499d3f0db57" />

- Designing the Forest:
<img width="600" alt="image" src="https://github.com/user-attachments/assets/f04e6887-2c85-47df-be12-d02fccd11e23" />

- Dungeon Entry:
<img width="600" alt="image" src="https://github.com/user-attachments/assets/bb2ae0a1-20e7-43bb-8ea4-ba3b8d3b1279" />

- Inside Dungeon:
<img width="600" alt="image" src="https://github.com/user-attachments/assets/7190e1f1-5ed3-49e0-97fd-8b5e81927e62" />


If you’re curious about how everything works under the hood, the wiki goes into much more detail :)

### 📒 [GAME WIKI](https://github.com/KekSy123/basic-unity-rpg/wiki)




