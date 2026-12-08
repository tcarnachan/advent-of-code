import math

with open("res/day8.txt") as f:
  seed, start, length = [l.split(": ")[1] for l in f.read().splitlines()]
  start, length = int(start), int(length)

# Part 1
password = seed
n = 0
while len(password) < start + length:
  password = password + password[n:n+n+1][::-1]
  n += 1
print(password[start-1:start+length-1])

# Part 2
def get_char_at(i):
  if i < len(seed): return seed[i]

  # Shift both i and boundary by len(seed), cancels out later when you do i - boundary
  i -= len(seed)
  """
  to get boundary, find largest n such that: n * (n + 1) / 2 < i

  n * (n + 1) / 2 = i
  n^2 + n - 2i = 0
  n = .5 * [ -1 +/- sqrt(1 + 8i) ]
  """
  n = math.floor((-1 + math.sqrt(1 + 8 * i)) / 2)
  boundary = n * (n + 1) // 2
  # This boundary contains characters taken from n, n+1, ..., n+n
  # but in reverse, so the character k chacters after the boundary comes
  # from the character at n + n - k
  return get_char_at(2 * n - (i - boundary))

start += 100000000000000
password = ""
for i in range(start, start + length):
  password += get_char_at(i - 1)
print(password)