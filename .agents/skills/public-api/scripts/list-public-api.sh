#!/bin/sh
# Prints each public declaration of the library with its file.
set -eu
grep -rn --include='*.cs' --exclude-dir=bin --exclude-dir=obj -E '^ *public ' src
