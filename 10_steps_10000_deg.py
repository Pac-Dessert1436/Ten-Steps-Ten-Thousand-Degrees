import pygame
from math import radians, sin, cos
from pygame import Vector2


def rand_deg() -> int: 
    from random import randint
    return randint(0, 3) * 90


pygame.init()
pygame.font.init()

# Screen setup
SCREEN_WIDTH, SCREEN_HEIGHT = 800, 600
screen = pygame.display.set_mode((SCREEN_WIDTH, SCREEN_HEIGHT))
pygame.display.set_caption("Ten Steps, Ten Thousand Degrees")

# Game variables
clock = pygame.time.Clock()
dt: float = 0
running: bool = True
score: int = 0
moves_left: int = 10

# Disk grid (5x5)
disks: list[list[int]] = [[rand_deg() for _ in range(5)] for _ in range(5)]

# Rotation variables
rotation_table: dict[int, Vector2] = {
    0: Vector2(0, -1),  # up
    90: Vector2(1, 0),   # right
    180: Vector2(0, 1),  # down
    270: Vector2(-1, 0)  # left
}
rotation_queue: list[tuple[int, int]] = []

# Animation variables
animating: bool = False
current_animation: tuple | None = None
animation_speed: float = 5.0  # Degrees per frame

# Fonts
large_font = pygame.font.SysFont("Lucida Console", 36, bold=True)
small_font = pygame.font.SysFont("Lucida Console", 24, bold=True)

# Colors
BACKGROUND_COLOR = (15, 20, 30)
GRID_COLOR = (40, 50, 70)
DISK_INNER_COLOR = (50, 60, 90)
DISK_OUTER_COLOR = (80, 100, 150)
POINTER_COLOR = (220, 60, 60)
HIGHLIGHT_COLOR = (100, 180, 255)
TEXT_COLOR = (220, 220, 220)
SCORE_COLOR = (80, 200, 120)
MOVES_COLOR = (240, 180, 60)


def draw_disk(center: Vector2, radius: int, rotation: int, is_highlighted: bool = False) -> None:
    """Draw a disk with pointer at the given rotation"""
    # Draw disk background
    pygame.draw.circle(screen, DISK_INNER_COLOR, center, radius)
    pygame.draw.circle(screen, DISK_OUTER_COLOR, center, radius, 3)

    # Highlight effect
    if is_highlighted:
        pygame.draw.circle(screen, HIGHLIGHT_COLOR, center, radius + 5, 2)

    # Draw pointer
    angle_rad = radians(rotation)
    end_x = center.x + radius * 0.8 * sin(angle_rad)
    end_y = center.y - radius * 0.8 * cos(angle_rad)
    pointer_end = Vector2(end_x, end_y)

    # Draw thicker pointer for better visibility
    pygame.draw.line(screen, POINTER_COLOR, center, pointer_end, 5)
    pygame.draw.circle(screen, POINTER_COLOR, center, radius * 0.15)


def draw_grid() -> None:
    """Draw the grid of disks"""
    cell_width = SCREEN_WIDTH // 5
    cell_height = SCREEN_HEIGHT // 5

    # Draw grid lines
    for i in range(1, 5):
        pygame.draw.line(screen, GRID_COLOR, (i * cell_width, 0),
                         (i * cell_width, SCREEN_HEIGHT), 2)
        pygame.draw.line(screen, GRID_COLOR, (0, i * cell_height),
                         (SCREEN_WIDTH, i * cell_height), 2)

    # Draw disks
    for row in range(5):
        for col in range(5):
            center = Vector2(col * cell_width + cell_width // 2,
                             row * cell_height + cell_height // 2)
            radius = min(cell_width, cell_height) // 3

            # The disk will be highlighted when being animated
            draw_disk(center, radius, disks[row][col],
                      current_animation is not None and current_animation[0] == (row, col))


def draw_ui() -> None:
    """Draw the game UI elements"""
    # Draw score
    score_text = small_font.render(f"Score: {score}", True, SCORE_COLOR)
    screen.blit(score_text, (20, 20))

    # Draw moves left
    moves_text = small_font.render(f"Moves: {moves_left}", True, MOVES_COLOR)
    screen.blit(moves_text, (20, 60))

    # Draw instructions
    instructions = "Click on a disk to start a chain reaction." if \
        moves_left > 0 else "Thanks for playing. Press 'R' to play again."

    if not animating:
        instr_text = small_font.render(instructions, True, (180, 180, 220))
        screen.blit(instr_text, (SCREEN_WIDTH // 2 -
                    instr_text.get_width() // 2, SCREEN_HEIGHT - 40))

    # Draw game over message
    if moves_left == 0 and not animating:
        game_over = large_font.render("GAME OVER", True, (220, 80, 80))
        screen.blit(game_over, (SCREEN_WIDTH // 2 -
                    game_over.get_width() // 2, SCREEN_HEIGHT // 2 - 50))

        final_score = small_font.render(
            f"Final Score: {score}", True, SCORE_COLOR)
        screen.blit(final_score, (SCREEN_WIDTH // 2 -
                    final_score.get_width() // 2, SCREEN_HEIGHT // 2 + 20))


def handle_click(pos: tuple[int, int]) -> None:
    """Handle a mouse click on the grid"""
    global moves_left, animating, rotation_queue

    if moves_left <= 0 or animating:
        return

    cell_width = SCREEN_WIDTH // 5
    cell_height = SCREEN_HEIGHT // 5

    col = pos[0] // cell_width
    row = pos[1] // cell_height

    if 0 <= row < 5 and 0 <= col < 5:
        moves_left -= 1
        animating = True
        # Initialize chain variables
        rotation_queue = [(row, col)]
        # Start first animation
        next_animation()


def next_animation() -> None:
    """Start the next animation in the queue"""
    global current_animation, animating, rotation_queue

    if rotation_queue:
        row, col = rotation_queue.pop(0)
        current_animation = (
            (row, col), disks[row][col], (disks[row][col] + 90) % 360, 0.0)
    else:
        current_animation = None
        animating = False


def update_animation() -> None:
    """Update the current animation"""
    global current_animation, disks, score, rotation_queue

    if not current_animation:
        return

    (row, col), start_rot, target_rot, progress = current_animation
    progress += animation_speed

    # Calculate intermediate rotation
    if progress < 90:
        disks[row][col] = int(start_rot + progress) % 360
        current_animation = ((row, col), start_rot, target_rot, progress)
    else:
        # Animation complete
        disks[row][col] = target_rot
        score += 90  # Each rotation is worth 90 points

        # Calculate next disk using updated rotation
        direction = rotation_table[disks[row][col]]
        next_row = row + int(direction.y)
        next_col = col + int(direction.x)

        # Check if next disk is valid and not visited
        if 0 <= next_row < 5 and 0 <= next_col < 5:
            if (next_row, next_col):
                rotation_queue.append((next_row, next_col))

        # Move to next animation in queue
        next_animation()


# Main game loop
while running:
    for event in pygame.event.get():
        match event.type:
            case pygame.QUIT:
                running = False
            case pygame.MOUSEBUTTONDOWN if event.button == 1:
                handle_click(event.pos)
            case pygame.KEYDOWN if event.key == pygame.K_r:
                # Reset the entire game
                score = 0
                moves_left = 10
                animating = False
                rotation_queue = []
                current_animation = None
                for i in range(5):
                    for j in range(5):
                        disks[i][j] = rand_deg()

    # Update animation
    if animating:
        update_animation()

    # Drawing
    screen.fill(BACKGROUND_COLOR)
    draw_grid()
    draw_ui()

    pygame.display.flip()
    dt = clock.tick(60) / 1000  # Delta time in seconds

pygame.quit()
