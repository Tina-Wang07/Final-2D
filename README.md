# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
11.23 I finished the A/D movement and animation of player kicking, Idle, jumping and walking. And also I finished the tile map.https://docs.google.com/document/d/1SYW49XZWZWClZ_oHEewMA39_3Rs7P_EdozaBswgfE1c/edit?usp=sharing

The first problem is kick the item. At the first, I click space, the kicking animation can played. But the item were not move. So I used Debug.Log() to check the code and found that the kick object was turning on, but the collider wasn't detecting the item. So I fixed KickLeft and KickRight Box Collider 2D setting (let the collider more big and cover the player one side), and turned on Is Trigger, and used OnTriggerEnter2D() in KickAttack.cs. 

Another problem is setting the time and checklist. At first, checklist wasn't appeared, and I used List<GameObject> in GameController to saved the item that will be kicked. And I created ChecklistItem prefab, and used Instantiate() in HUD.cs to create checklist automatically. And I let Checklist, ChecklistItem prefab and timer text connected. Also, for the animator, I put walking, jumping, Idle and kicking in the map. And made line to let them connected.  

### Milestone 2
11.30 in class: I finished destroyed, sound effect, and explosion VFX. https://docs.google.com/drawings/d/1DJT0UwVPRoBatstTAxclinn38MQ8MLmVE7FdcHt02TI/edit?usp=sharing

One problem was that the explosion animation kept playing over and over again. To fix this problem, I turned off Loop Time in the animation settings. Then, I used Time.deltaTime and Destroy() in TimedDestroy.cs to make the explosion effect disappear automatically after 0.85 seconds.

When I was working on the scoring system, I used an enum to separate the items into three types and used a switch statement in GameController.cs to count each type of item. At first, I forgot to pass the _rarity parameter, so it caused an error. I checked the Console, found the problem, and fixed the code. Finally, I completed the score display, the Game Over screen, and the final score calculation. I also added background music, more items, and decorations to make the game more interesting.


## Playtesting Reports
### Milestone 1
#### Report 1
The gameplay worked well, and I didn’t run into any problems while playing. One small visual issue is that some of the wall tiles don’t line up.

#### Report 2
The game was quite interesting with nice responsive inputs. I also really like the blocky design/texture packet that makes the game feel old school and nostalgic.

### Milestone 2
#### Report 1
I like the art style and the idea of a cat kicking different food items. But I found that I can walk out the wall, so I think you need to check your tile map.

#### Report 2
I really like your decorations! But when I press the "reload" button, I can no longer jump again, but all other buttons work fine. Another thing is that when I accidentally fly something away, that object will keep flying upwards and won't fall to the ground.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
