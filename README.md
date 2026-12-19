# Humanoid Locomotion Tools

Unity Package Manager package for Unity 6.3.

## Installation

- **From disk:** In Unity, open **Window > Package Manager**, open the **+** menu, select **Install package from disk**, and choose this folder's `package.json`.
- **From GitHub (once a repository is available):** Put this package at the repository root. In Unity's Package Manager, choose **Install package from git URL** and enter `https://github.com/vozz777/unity-humanoid-locomotion.git`. A specific release can be selected by appending its Git tag, for example `#v0.1.0` once that tag exists.

## Usage

- **LocomotionFacing**: add to an animated Humanoid with Hips and Spine. Call SetVelocity with character-local movement in m/s each frame. If present, the optional Float parameter MoveDir is set to +1 or -1; configure the locomotion state's speed multiplier to use it. The animated pose must refresh the relevant bones each frame; do not combine this unmodified with competing post-animation bone writes.
- **FootSpeed.TryMeasure**: editor-only measurement for in-place, non-empty clips on a Humanoid with both foot bones and uniform positive scale. It samples a clean transform-only preview and estimates effective speed using the median horizontal foot speed near the lowest part of each foot's trajectory. Returns false if no usable planted-foot samples are found. Treat results as a tuning estimate, not a contact solver. Blender/export pipelines and muscle-curve imports should be checked on target clips.
- **Neutral animation check**: import the sample to build a simple articulated rig and run the checks via Tools > Humanoid Locomotion > Run Neutral Check. No imported model or artwork.

## License

MIT. See [LICENSE.md](LICENSE.md).



