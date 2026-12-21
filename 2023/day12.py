from collections import defaultdict, deque

with open("inputs/day12.txt") as f:
  inp = f.read().splitlines()

def count_arrangements(springs, nums):
  nums = [int(n) for n in nums.split(',')] + [0]
  arrangements = 0
  
  # (ix, group, amount) -> number of solutions
  solutions = defaultdict(int)
  solutions[(0, 0, 0)] = 1
  to_visit = deque([(0, 0, 0)])
  visited = { (0, 0, 0) }

  def update_node(node, n):
    ix, group, amount = node

    if (
      group == len(nums) or amount > nums[group] or
      ix == len(springs) and not (
        group == len(nums) - 1 and amount == 0
        or group == len(nums) - 2 and amount == nums[-2])
    ): return

    solutions[node] += n
    if node not in visited:
      visited.add(node)
      to_visit.append(node)

  while to_visit:
    curr = to_visit.popleft()
    ix, group, amount = curr
    n = solutions[curr]

    if ix == len(springs):
      arrangements += solutions[curr]
      continue

    match springs[ix]:
      case '.':
        if amount == 0:
          update_node((ix + 1, group, amount), n)
        if amount == nums[group]:
          update_node((ix + 1, group + 1, 0), n)
      case '#':
        update_node((ix + 1, group, amount + 1), n)
      case '?':
        # Forced
        if amount > 0:
          if amount == nums[group]:
            update_node((ix + 1, group + 1, 0), n)
          else: update_node((ix + 1, group, amount + 1), n)
        # Try both
        else:
          update_node((ix + 1, group, 1), n)
          update_node((ix + 1, group, 0), n)
  
  return arrangements

# Part 1
print(sum(count_arrangements(*line.split()) for line in inp))

# Part 2
total = 0
for line in inp:
  springs, nums = line.split()
  springs = "?".join(springs for _ in range(5))
  nums = ",".join(nums for _ in range(5))
  total += count_arrangements(springs, nums)
print(total)