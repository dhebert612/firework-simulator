# Exercise 1: Timing Application
Each time is an average run of 100
Ex. Average time for 1000 fireworks over 100 runs.

| Number of Fireworks | Debug Time (ms) | Release Time (ms) |
| ------------------- | --------------- | ----------------- |
| 100                 | 38              | 13                |
| 1000                | 493             | 277               |
| 5000                | 4394            | 3140              |
| 10000               | 9647            | 7359              |

![debug mode](./Screenshots/debug.png)
![release mode](./Screenshots/release.png)

How are the times different between debug and release?
Debug mode is slower since the compiler truns off optimizations so we have the raw code, it also keeps track of extra info which can add extra work for the CPU and makes our program slower.
Unlike release mode which is optimized by .net and runs much faster which can see by the results.

Explain the trend you see with the time and change in the number of fireworks.
The more I add fireworks to the environment the more time it takes for all fireworks to finish and they increase roughly in proportion.
We can see that growth with the 5000 and 10000 it goes from 4384ms to 9647ms which is almsot doubled, both in time and fireworks.
We can also see that the time grows really fast when you increase the amount of fireworks running 10000 fireworks 100 times took me around 10 minutes.

Describe how you would benchmark other types of firework.
To benchmark other types of fireworks, I would keep the same setup I have but replace the type of firework I add into the FireworkEnv.

# Exercise 2: Proposing improvements
I can improve my program by making my FireworkEnvironment run the foreach loop on update run in parallel. This will allow the program to utilize other CPU cores
since they don't depend on each other its okay for them to finish and start in a random order.
Same idea for Fireworks.cs in the update method we can expirment with parallel loops for each particle, it might be worse to add parallel loops as the 
amount of particles might be to small to see the difference and just create extra overhead that will just add time to our program.

# Improvments

| Number of Fireworks | Debug Time (ms) | Release Time (ms) |
| ------------------- | --------------- | ----------------- |
| 100                 | 12              | 8                 |
| 1000                | 192             | 166               |
| 5000                | 2385            | 2262              |
| 10000               | 6033            | 5327              |

![debug mode](./Screenshots/afterDebug.png)
![release mode](./Screenshots/afterRelease.png)

The results after doing performance fixes are significantly better than the original. We can see that in debug mode the time was reduced by almost half.
I decided to make the update function in FireworkEnvironment run in parallel if they reached more then 8 fireworks. I also decided to reduce the amount of vertices a circle would have so that there would be less caluclations,
While testing my game I coulnd't see a difference between 50 vertices vs 12 vertices.