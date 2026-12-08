# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
TODO.

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
### Bug

The bug I encountered was the Player not animating. My Debug.Logs told me that everything was working, but nothing was moving, and the Kick was moving to different animation states randomly once I hit space. To fix this, I went into the animation controller to see how everything was working. I saw that all the transitions were working, but some of the states didn't have animations plugged in to reference. I created a few different animations for walking and idling, and set their speeds in the animation controller. Once I did this, walking only started sometimes, so I took to my code. I added if statements to play the different animation states at different times as well as changing the animation parameters so that they wouldn't conflict. "walk" and "do not walk" events were happening at the same time in code for walking in both directions. What I did was I commented one, and combined the two pieces into one if statement that went left, and an else that went right. After this, my character started functioning properly.
#### Report 1
"playtest report: the game has a unique platforming level, movement and kick controls are working as intended and the double jump is disabled. animation states are completed, and could use some further polish for the idle animation specifically but that's not necessary. for milestone one, all the game is missing is the timer and checklist UI. Otherwise, the game looks great so far!"

#### Report 2
"level design is cute and well put together, seems like quite a few of the requirements are not met. The arrow keys do work and so does the animation. With a bit more time I think you could get everything fixed!"

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
