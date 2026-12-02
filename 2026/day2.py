from collections import Counter
from itertools import permutations

with open("res/day2.txt") as f:
  input_instrs = f.read().strip()

waypoints = "roygbv"
lookup = { e: i for i, e in enumerate(waypoints) }
length = len(waypoints)

def follow(instrs):
  dist = 0
  curr = 0
  for inst in instrs:
    new = lookup[inst]
    if new == curr: dist += length
    elif new > curr: dist += new - curr
    else: dist += length - curr + new
    curr = new
  return dist

# Part 1
print(follow(input_instrs))

# Part 2
counts = Counter(input_instrs)
max_dist = 0
for p in permutations(waypoints):
  tmp_instrs = ""
  for wp in p:
    tmp_instrs += wp * counts[wp]
  dist = follow(tmp_instrs)
  if dist > max_dist:
    max_dist = dist
print(max_dist)