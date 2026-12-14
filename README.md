# GDIM 31 Final: 2D
## Devlogs

## Playtesting Reports
### Milestone 1
#### Report 1
The game flows extremely well, with movement and animations playing at the right times. Items explode on cue, but keep exploding once kicked. The timer works well, same with the checklist, but the item counter does not change. Lots of good stuff and only minor bugs to work out! (Judas Bai's game)

#### Report 2
The game moves smoothly and the various animations work, but there seems to be an issue with the kick physics and how it interacts with the objects. There are a few places I cannot get to, but everything else works fine. Thumbs up! (Muphone. from Discord's game in GDIM server)
### Milestone 2
#### Report 1
The game is very fast, but everything works as intended. The explosion and kick physics work as expected, and the item counter goes up when you destroy an item. Good job. (Miscellanies on Discord's game in GDIM server)
#### Report 2
Very smooth game with animations, kick physics, and explosions all working. Rarity and the item counter work well, and the checklist does its thing once I kick said item. Good game with a very cool level design! (Nalzaar from Discord's game in GDIM server)

## Milestone 1
### Bug

The bug I encountered was the Player not animating. My Debug.Logs told me that everything was working, but nothing was moving, and the Kick was moving to different animation states randomly once I hit space. To fix this, I went into the animation controller to see how everything was working. I saw that all the transitions were working, but some of the states didn't have animations plugged in to reference. I created a few different animations for walking and idling, and set their speeds in the animation controller. Once I did this, walking only started sometimes, so I took to my code. I added if statements to play the different animation states at different times as well as changing the animation parameters so that they wouldn't conflict. "walk" and "do not walk" events were happening at the same time in code for walking in both directions. What I did was I commented one, and combined the two pieces into one if statement that went left, and an else that went right. After this, my character started functioning properly.
#### Report 1
"playtest report: the game has a unique platforming level, movement and kick controls are working as intended and the double jump is disabled. animation states are completed, and could use some further polish for the idle animation specifically but that's not necessary. for milestone one, all the game is missing is the timer and checklist UI. Otherwise, the game looks great so far!"

#### Report 2
"playtest report: level design is cute and well put together, seems like quite a few of the requirements are not met. The arrow keys do work and so does the animation. With a bit more time I think you could get everything fixed!"

## Milestone 2
### Bug
  For Milestone 2, my main issue was that the explosions were not spawning when the player kicked items. This was odd, since I knew the kicking worked, it just wasn't connected to the explosion. To fix this, I went into the Kickable script to see what was going on. I saw that there was an if statement that spawned explosions if the item hit something with the tag Kick, but that was too vague and didn't specify what type of kick the item needed to find. To fix this, I created two new tags for the kicking gameObjects, LeftKick and RightKick. Then I made if statements that searched for these two tags. In here I spawn the explosionVfxPrefab and added code so that when the kick happens it gets rid of the original item. After testing, I saw that this still wasn't working, so I added the _wasKicked variable inside, since the explosion only activates when this is active. Inside the explosion, i added the TimedDestroy script to make sure it despawned after a certain period of time. Once this was all compiled my explosions worked.

#### Report 1
"playtest report: timer, animations, and controls work. Objects explode upon being kicked. The checklist UI does not work as intended."

#### Report 2
"playtest report: The game runs well, with the player movement being dynamic and the explosions and kicking mechanics working as intended. There is a unique platform design that the player can navigate through. No bugs were found however the points counter system UI and final scores are missing features for milestone 2."

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
