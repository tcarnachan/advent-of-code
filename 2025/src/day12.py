with open("res/day12.txt") as f:
  *presents, regions = f.read().split("\n\n")

areas = []
for p in presents:
  label, grid = p.split(":")
  assert(int(label) == len(areas))
  areas.append(grid.count('#'))

# Filter out trivial cases
solvable, to_check = 0, []
for region in regions.splitlines():
  area, ps = region.split(": ")
  ps = [int(n) for n in ps.split()]
  area = tuple(int(n) for n in area.split('x'))
  # Unsolvable
  if area[0] * area[1] < sum(e * areas[i] for i, e in enumerate(ps)):
    continue
  # Trivially solvable
  if area[0] * area[1] >= sum(ps) * 9:
    solvable += 1
  else:
    to_check.append((area, ps))

# I got spoiled on this because I saw people complaining about today being a troll
print(solvable, to_check)