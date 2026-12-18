#!/bin/bash
set -e
dotnet publish -c Release -o publish
sed -i 's|<base href="/" />|<base href="/Aim-Trainer/" />|' publish/wwwroot/index.html
touch publish/wwwroot/.nojekyll
cp publish/wwwroot/index.html publish/wwwroot/404.html
cd publish/wwwroot
git add -A
git commit -m "Update"
git push
echo "Fertig! https://eeeeeeeeeris.github.io/Aim-Trainer/"