# Week 7 Assignment -- Code Review & Technical Excellence

### Feedback From a Mentor

I talked to my Dad this weekend, who was formerly a full stack developer and has Rust experience, and here is his feedback:

"The draw function is doing too much -- it's handling game logic, level layout rendering, UI updates, and sprite drawing. 
Consider breaking it into smaller helper functions to isolate responsibilities and improve readability"

### Proposed Changes

I have not yet implemented this, but I am looking into seperating out my draw function into several helper functions like so:

```
fn draw(&mut self, ctx: &mut Context) -> GameResult {
    let mut canvas = graphics::Canvas::from_frame(ctx, graphics::Color::BLACK);
    self.draw_background(&mut canvas);
    self.draw_level_tiles(&mut canvas);
    self.draw_entities(&mut canvas);
    self.draw_ui(&mut canvas);
    canvas.finish(ctx)?;
    Ok(())
}
```

### Impact This Change Will Have

Breaking the draw function into smaller helper functions will make the code much easier to read and maintain. 
Each part of the screen will be handled in its own clear section, which will make it easier to make visual changes or debug specific areas in the future. 
This should improve both the structure of my codebase and the overall development experience as the project grows.