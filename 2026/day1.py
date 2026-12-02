from collections import Counter

with open("res/day1.txt") as f:
  ids = [int(line) for line in f.read().splitlines()]

ordered = [t[0] for t in Counter(ids).most_common()]
# Part 1
print(ordered[0] * ordered[1] * ordered[2])
# Part 2
print(ordered[-1] * ordered[-2] * ordered[-3])