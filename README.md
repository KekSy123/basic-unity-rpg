# 🗡️ About the Game

This is an RPG prototype I originally built for my high school diploma back in **2021**, created in **Unity** as my first serious attempt at building a full game system.

It takes inspiration from games like **Diablo** and **RuneScape** and includes movement, combat, enemy AI, inventory, equipment, leveling, and more.

Now I also use it as a space to test my 3D models and I still update 
it occasionally and refine some of its core logic systems.

If you’re curious about how everything works under the hood, the wiki goes into much more detail :)
### 📒 [GAME WIKI](https://github.com/KekSy123/basic-unity-rpg/wiki)

# ⭐ Feautures
## Player Movement 
Click on the ground movement so the player moves to that spot using a **NavMeshAgent** inspired by Diablo movement.

## Drag & Drop Inventory
Player can pick up items and store them in the inventory. 
If the inventory is full, no more items can be added.
Items can be consumed or dragged into equipment slots to equip them.

<img width="400" alt="image" src="https://github.com/user-attachments/assets/00756abd-a400-4f0d-9ae4-66e835cd33c9" />

## Quest System
Player can pick up quests by interacting with an NPC that has a quest module assigned.
Once the objectives are completed, the player can return to that NPC to redeem the reward or cancel the quest.

<img width="400" alt="image" src="https://github.com/user-attachments/assets/3ac6c17a-9731-40a6-bbb5-db39d1185f11" />

## Experience System
Defeating enemies gives the player XP.
Once enough XP player level will increase. For each level player gets perk which currently has no effect.

<img width="400"  alt="Screenshot 2026-01-27 at 08 33 43" src="https://github.com/user-attachments/assets/105f082c-af65-4bdb-9596-1f8ea2aebcf2" />

## Enemy Spawners
Enemies appear through a simple spawner with a defined radius.
When the player enters the spawn range, the enemies will spawn.

![Enemy Spawner](https://github.com/user-attachments/assets/bc74c154-137f-41bf-83f5-8bcbf7ce3671)

## Enemy Behaviour
After spawning, enemies detect the player, chase him, and attack when they are close enough.
If the player runs too far away, the enemy stops following and returns to idle:

<img width="400"  alt="image" src="https://github.com/user-attachments/assets/672ecde7-ab77-4532-8d9b-a98c0f732070" />

<img width="400" height="563" alt="image" src="https://github.com/user-attachments/assets/f3e41b8a-1fb8-4a3b-b5ff-77e4b2812ce3" />


## Environment design
For the game and level design, I wanted something that felt realistic but still a bit magical and mystical. I ended up going with the idea of an abandoned forest surrounding a small town, with enemies lurking outside the safe area. The player would be able to explore the forest, fight enemies, and return to the town to accept quests. And it also gave me a chance to practice my own level design ideas.

- Designing the town:
<img width="400" alt="image" src="https://github.com/user-attachments/assets/727301cf-b9a6-4a6c-9d63-303d6ed7bcd2" />

<img width="400" alt="image" src="https://github.com/user-attachments/assets/d674c430-0386-4ce6-bb0d-87f6ba89c662" />

- Designing the Forest:
<img width="600" alt="image" src="https://github.com/user-attachments/assets/60c0b520-2873-4503-8e12-1c68b54e6b99" />

- Dungeon Entry:
<img width="600" alt="image" src="https://github.com/user-attachments/assets/4f9b2f9e-7def-434d-8a5a-5013f38c56c1" />

- Inside Dungeon:
<img width="600" alt="image" src="https://github.com/user-attachments/assets/7684b933-5bd3-4649-ab38-bd822d9bcd65" />








