Option Strict On
Option Infer On
Imports VbPixelGameEngine

Public NotInheritable Class Program
    Inherits PixelGameEngine

    Private m_score As Integer, m_movesLeft As Integer, m_diskGrid As Integer(,)

    Private ReadOnly m_rotationTable As New Dictionary(Of Integer, Vi2d) From {
        {0, New Vi2d(0, -1)},  ' Up
        {90, New Vi2d(1, 0)},   ' Right
        {180, New Vi2d(0, 1)},  ' Down
        {270, New Vi2d(-1, 0)}  ' Left
    }
    Private ReadOnly m_rotationQueue As New Queue(Of Vi2d)

    Private Class AnimationDetails
        Public Property Row As Integer
        Public Property Column As Integer
        Public Property StartRotation As Integer
        Public Property TargetRotation As Integer
        Public Property Progress As Single
    End Class

    Private m_currentAnim As New AnimationDetails
    Private m_animating As Boolean = False
    Private Const ANIM_SPEED As Integer = 500

    Private ReadOnly BackgroundColor As New Pixel(15, 20, 30)
    Private ReadOnly GridColor As New Pixel(40, 50, 70)
    Private ReadOnly DiskInnerColor As New Pixel(50, 60, 90)
    Private ReadOnly DiskOuterColor As New Pixel(80, 100, 150)
    Private ReadOnly PointerColor As New Pixel(220, 60, 60)
    Private ReadOnly HighlightColor As New Pixel(100, 180, 255)
    Private ReadOnly TextColor As New Pixel(220, 220, 220)
    Private ReadOnly ScoreColor As New Pixel(80, 200, 120)
    Private ReadOnly MovesColor As New Pixel(240, 180, 60)

    Public Sub New()
        AppName = "Ten Steps, Ten Thousand Degrees"
    End Sub

    Friend ReadOnly Property InitialDiskGrid As Integer(,)
        Get
            Dim diskGrid(4, 4) As Integer
            For i As Integer = 0 To 4
                For j As Integer = 0 To 4
                    diskGrid(i, j) = 90 * (Rand Mod 4)
                Next j
            Next i
            Return diskGrid
        End Get
    End Property

    Friend Shared Sub Main()
        With New Program
            If .Construct(screenW:=400, screenH:=300, fullScreen:=True) Then .Start()
        End With
    End Sub

    Protected Overrides Function OnUserCreate() As Boolean
        m_diskGrid = InitialDiskGrid
        m_score = 0
        m_movesLeft = 10
        m_animating = False
        m_rotationQueue.Clear()
        m_currentAnim = Nothing
        Return True
    End Function

    Private Sub DrawDisk(center As Vi2d, radius As Integer, rotation As Integer,
                         Optional isHighlighted As Boolean = False)
        ' Draw disk background
        FillCircle(center, radius, DiskInnerColor)
        DrawCircle(center, radius, DiskOuterColor)

        ' Highlight effect
        If isHighlighted Then DrawCircle(center, radius + 5, HighlightColor)

        ' Draw pointer
        Dim angleRad As Single = rotation * MathF.PI / 180.0F
        Dim endX As Integer = center.x + CInt(radius * 0.8 * MathF.Sin(angleRad))
        Dim endY As Integer = center.y - CInt(radius * 0.8 * MathF.Cos(angleRad))
        Dim pointerEnd As New Vi2d(endX, endY)

        ' Draw thicker pointer for better visibility
        FillCircle(center, CInt(radius * 0.15), PointerColor)
        DrawLine(center, pointerEnd, PointerColor)
    End Sub

    Private Sub DrawGrid()
        Dim cellWidth As Integer = ScreenWidth() \ 5
        Dim cellHeight As Integer = ScreenHeight() \ 5

        ' Draw grid lines
        For i As Integer = 1 To 4
            DrawLine(i * cellWidth, 0, i * cellWidth, ScreenHeight, GridColor)
            DrawLine(0, i * cellHeight, ScreenWidth(), i * cellHeight, GridColor)
        Next i

        ' Draw disks
        For row As Integer = 0 To 4
            For col As Integer = 0 To 4
                Dim center As New Vi2d(
                    col * cellWidth + cellWidth \ 2, row * cellHeight + cellHeight \ 2
                )
                Dim radius As Integer = Math.Min(cellWidth, cellHeight) \ 3

                ' Check if this disk is being animated
                Dim animatingThis As Boolean = False
                If m_currentAnim IsNot Nothing Then
                    animatingThis = (m_currentAnim.Row = row AndAlso
                        m_currentAnim.Column = col)
                End If

                DrawDisk(center, radius, m_diskGrid(row, col), animatingThis)
            Next col
        Next row
    End Sub

    Private Sub DrawUI()
        Dim firstLinePos As New Vi2d(20, 20), secondLinePos As New Vi2d(20, 50)
        ' Draw score and moves left while playing; otherwise, the game over message.
        If m_movesLeft > 0 OrElse m_animating Then
            DrawString(firstLinePos, $"Score: {m_score}", ScoreColor)
            DrawString(secondLinePos, $"Moves: {m_movesLeft}", MovesColor)
        Else
            DrawString(firstLinePos, "GAME OVER", New Pixel(255, 100, 100), 2)
            DrawString(secondLinePos, $"Final Score: {m_score}", ScoreColor)
        End If

        ' Draw instructions
        Dim instructions As String =
            If(m_movesLeft > 0, "Click on a disk to start a chain reaction.",
               "Thanks for playing. Press ""R"" to play again.")
        If Not m_animating Then DrawString(25, 275, instructions, TextColor)
    End Sub

    Private Sub HandleClick()
        If m_movesLeft <= 0 OrElse m_animating Then Exit Sub

        Dim row As Integer = 5 * GetMouseX \ ScreenWidth
        Dim col As Integer = 5 * GetMouseY \ ScreenHeight

        If row >= 0 AndAlso row < 5 AndAlso col >= 0 AndAlso col < 5 Then
            m_movesLeft -= 1
            m_animating = True
            ' Initialize chain variables
            m_rotationQueue.Clear()
            m_rotationQueue.Enqueue(New Vi2d(row, col))
            ' Start first animation
            NextAnimation()
        End If
    End Sub

    Private Sub NextAnimation()
        If m_rotationQueue.Count = 0 Then
            m_currentAnim = Nothing
            m_animating = False
            Exit Sub
        End If

        Dim pos As Vi2d = m_rotationQueue.Dequeue()
        m_currentAnim = New AnimationDetails With {
            .Row = pos.y,
            .Column = pos.x,
            .StartRotation = m_diskGrid(pos.y, pos.x),
            .TargetRotation = (m_diskGrid(pos.y, pos.x) + 90) Mod 360,
            .Progress = 0.0F
        }
    End Sub

    Private Sub UpdateAnimation(dt As Single)
        If m_currentAnim Is Nothing Then Exit Sub

        With m_currentAnim
            .Progress += ANIM_SPEED * dt

            ' Calculate intermediate rotation
            If .Progress < 90 Then
                m_diskGrid(.Row, .Column) = CInt(.StartRotation + .Progress) Mod 360
            Else
                ' Animation complete
                m_diskGrid(.Row, .Column) = .TargetRotation
                m_score += 90 ' Each rotation is worth 90 points

                ' Calculate next disk using updated rotation
                Dim direction As Vi2d = m_rotationTable(m_diskGrid(.Row, .Column))
                Dim nextRow As Integer = .Row + direction.y
                Dim nextCol As Integer = .Column + direction.x
                Dim nextPos As New Vi2d(nextCol, nextRow)

                ' Check if next disk is valid and not visited
                If nextRow >= 0 AndAlso nextRow < 5 AndAlso nextCol >= 0 AndAlso 
                    nextCol < 5 Then m_rotationQueue.Enqueue(nextPos)

                ' Move to next animation in queue
                NextAnimation()
            End If
        End With
    End Sub

    Protected Overrides Function OnUserUpdate(elapsedTime As Single) As Boolean
        Clear(BackgroundColor)

        ' Handle input
        If GetMouse(0).Pressed Then HandleClick()
        If GetKey(Key.R).Pressed Then Call OnUserCreate()

        ' Update animation
        If m_animating Then UpdateAnimation(elapsedTime)

        ' Draw everything
        DrawGrid()
        DrawUI()
        Return Not GetKey(Key.ESCAPE).Pressed
    End Function
End Class