import os
from datetime import datetime
import json
from fastapi import FastAPI
import uvicorn
import trimesh
import pyvista as pv
app = FastAPI()

def get_prew(directory: str):
    tri_mesh = trimesh.load(directory)

    if isinstance(tri_mesh, trimesh.Scene):
        mesh = pv.wrap(tri_mesh.dump(concatenate=True))
    else:
        mesh = pv.wrap(tri_mesh)
    plotter = pv.Plotter(off_screen=True)
    plotter.add_mesh(mesh, color="white")
    plotter.screenshot("fast_result.png")
    return 1


def get_3d_files(directory: str):
    extensions = ('.obj', '.stl', '.glb', '.gltf')
    found_files = []
    
    for dirpath, _, filenames in os.walk(directory):
        for filename in filenames:
            full_path = os.path.join(dirpath, filename)
            size_file =os.path.getsize(full_path)
            if filename.lower().endswith(extensions):
                size = size_file
                if size_file> 1024*1024*1024:
                    size =str( size_file//(1024*1024*1024))+" Gb."
                elif size_file> 1024*1024:
                    size = str(size_file//(1024*1024))+" Mb."
                elif size_file> 1024:
                    size = str(size_file//1024) +" Kb."
                    
                ctime = os.path.getctime(full_path)
                date_str = datetime.fromtimestamp(ctime).strftime("%Y-%m-%d %H:%M:%S")

                found_files.append({
                        "name": filename,
                        "size": size,
                        "date": date_str,
                        "path": full_path
                    })
    return found_files


@app.get("/scan")
async def scan_folder(path: str):
    return get_3d_files(path)
@app.get("/prev")
async def prev(path: str):
    return get_prew(path)

if __name__ == "__main__":
    # log_config=None отключает попытки uvicorn писать в несуществующую консоль
    uvicorn.run(app, host="127.0.0.1", port=8008, log_config=None)