with open("input.txt") as f:
    inp = f.read().splitlines()

a, b = 0, 0
for i in range(len(inp[0])):
  n = sum(e[i] == '0' for e in inp) > len(inp) // 2
  a = a * 2 + n
  b = b * 2 + 1 - n
print(f"Part 1: {a * b}")

def update(l, f):
  if len(l) == 1: return l
  x, y = [], []
  for e in l:
    [y, x][e[i] == '0'].append(e)
  return [y, x][f(len(x), len(y))]

a, b = list(inp), list(inp)
for i in range(len(inp[0])):
  a = update(a, lambda x, y: x >  y)
  b = update(b, lambda x, y: x <= y)
print(f"Part 2: {int(a[0], 2) * int(b[0], 2)}")