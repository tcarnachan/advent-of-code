with open("res/day7.txt") as f:
  instructions: dict[str, str] = dict()
  for line in f.read().splitlines():
    loc, instrs = line.split(" is ")
    instructions[loc] = instrs

cache = dict()
def get_location(target):
  if target in cache:
    return cache[target]
  instr = instructions[target]
  if instr.startswith("at"): # X is at 123,456
    loc = [int(i) for i in instr.split()[1].split(",")]
  elif "from" in instr: # Y is -2,+8 from X
    delta, _, ref = instr.split()
    dx, dy = [int(i) for i in delta.split(",")]
    rx, ry = get_location(ref)
    loc = [rx + dx, ry + dy]
  elif instr.startswith("between"): # Z is between X and Y
    _, lhs, _, rhs = instr.split()
    x1, y1 = get_location(lhs)
    x2, y2 = get_location(rhs)
    loc = [(x1 + x2) // 2, (y1 + y2) // 2]
  cache[target] = loc
  return loc

print(",".join(map(str,get_location("SHOVEL"))))