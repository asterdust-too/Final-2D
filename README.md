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
TODO.

#### Report 2
TODO.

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
